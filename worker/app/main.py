"""
AegisFlow — Analysis Worker
Zero-Trust AI Pipeline: PySpark ile dağıtık duygu analizi,
HMAC-SHA256 hash-chain, epoch seal ve PII anonimleştirme.
"""
import logging
import os
import sys

from flask import Flask, jsonify, request
from pyspark.sql import SparkSession

from app.config import WORKER_PORT, SPARK_DRIVER_MEMORY, SPARK_SHUFFLE_PARTITIONS
from app.pipeline.anonymizer import get_masked_user, scrub_pii_from_text
from app.pipeline.classifier import classify_sentiment, classify_category
from app.pipeline.mongo_writer import write_results, update_job_status
from app.pipeline.epoch_sealer import forge_epoch_seal
from app.utils.file_reader import read_file

logging.basicConfig(level=logging.INFO, stream=sys.stdout,
                    format="%(asctime)s [%(levelname)s] %(message)s")
log = logging.getLogger(__name__)

app = Flask(__name__)

spark: SparkSession | None = None


def get_spark() -> SparkSession:
    global spark
    if spark is None:
        spark = (SparkSession.builder
                 .appName("AegisFlow-ZeroTrust")
                 .master("local[*]")
                 .config("spark.driver.memory", SPARK_DRIVER_MEMORY)
                 .config("spark.sql.shuffle.partitions", SPARK_SHUFFLE_PARTITIONS)
                 .getOrCreate())
        spark.sparkContext.setLogLevel("WARN")
    return spark


def _run_pipeline(job_id: str, file_path: str):
    """
    Zero-Trust AI Pipeline ana akışı:
    1. Dosya okuma
    2. PySpark ile dağıtık işleme
    3. PII anonimleştirme + metin PII temizleme
    4. Duygu ve kategori sınıflandırma
    5. HMAC-SHA256 hash-chain ile MongoDB yazma
    6. Epoch seal mühürleme
    """
    log.info(f"Pipeline başlatıldı: job={job_id} file={file_path}")
    update_job_status(job_id, "Running")

    try:
        raw_rows = read_file(file_path)
        if not raw_rows:
            raise ValueError("Dosya boş veya geçerli satır içermiyor.")

        sc = get_spark()

        # PySpark RDD pipeline
        rdd = sc.sparkContext.parallelize(raw_rows)

        def process_row(row: dict) -> dict:
            comment = str(
                row.get("comment") or row.get("text") or row.get("review") or ""
            ).strip()

            # PII temizleme: metin içindeki e-posta, telefon vb. maskeleme
            scrubbed_comment = scrub_pii_from_text(comment)

            masked_user = get_masked_user(row)
            sentiment, score = classify_sentiment(scrubbed_comment)
            category = classify_category(scrubbed_comment)

            return {
                "masked_user": masked_user,
                "original_comment": scrubbed_comment,
                "sentiment": sentiment,
                "category": category,
                "score": score,
            }

        processed = rdd.map(process_row).collect()
        total = len(processed)

        # HMAC-SHA256 hash-chain ile MongoDB'ye yaz
        final_hash = write_results(job_id, processed)

        # Epoch seal mühürleme
        seal = forge_epoch_seal(job_id, final_hash, total)
        seal_info = f" seal={seal['_id'][:16]}..." if seal else " seal=disabled"

        update_job_status(job_id, "Completed", total=total, processed=total)
        log.info(
            f"Pipeline tamamlandı: job={job_id} records={total} "
            f"final_hash={final_hash[:16]}...{seal_info}"
        )

    except Exception as exc:
        log.error(f"Pipeline hatası: job={job_id} error={exc}", exc_info=True)
        update_job_status(job_id, "Failed", error=str(exc))
        raise


@app.route("/analyze", methods=["POST"])
def analyze():
    body = request.get_json(force=True, silent=True) or {}
    job_id = body.get("job_id")
    file_path = body.get("file_path")

    if not job_id or not file_path:
        return jsonify({"error": "job_id ve file_path gereklidir."}), 400

    if not os.path.exists(file_path):
        return jsonify({"error": f"Dosya bulunamadı: {file_path}"}), 404

    try:
        _run_pipeline(job_id, file_path)
        return jsonify({"status": "completed", "job_id": job_id}), 200
    except Exception as exc:
        return jsonify({"status": "failed", "job_id": job_id, "error": str(exc)}), 500


@app.route("/health", methods=["GET"])
def health():
    return jsonify({"status": "ok", "engine": "AegisFlow-ZeroTrust"}), 200


if __name__ == "__main__":
    app.run(host="0.0.0.0", port=WORKER_PORT, debug=False)
