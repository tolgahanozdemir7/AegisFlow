using AegisFlow.Application.Services;
using AegisFlow.Domain.Interfaces;
using AegisFlow.Infrastructure.Mongo;
using AegisFlow.Infrastructure.Repositories;
using AegisFlow.Infrastructure.Services;
using AegisFlow.Api.Security;
using AegisFlow.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ── Konfigürasyon ─────────────────────────────────────────────────
builder.Services.AddHttpContextAccessor();
builder.Services.Configure<MongoSettings>(builder.Configuration.GetSection("Mongo"));
builder.Services.Configure<FileStorageOptions>(builder.Configuration.GetSection("FileStorage"));

// ── MongoDB ───────────────────────────────────────────────────────
builder.Services.AddSingleton<MongoDbContext>();

// ── Kriptografik Altyapı ──────────────────────────────────────────
builder.Services.AddSingleton<IHashChainKeyProvider, EnvironmentKeyProvider>();

// ── Repository'ler ────────────────────────────────────────────────
builder.Services.AddScoped<IAnalysisJobRepository, AnalysisJobRepository>();
builder.Services.AddScoped<IAnalysisResultRepository, AnalysisResultRepository>();
builder.Services.AddScoped<IEpochSealRepository, EpochSealRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IQuarantineRepository, QuarantineRepository>();

// ── Zero-Trust Güvenlik Servisleri ────────────────────────────────
builder.Services.AddScoped<IHashChainService, HashChainService>();
builder.Services.AddScoped<IEpochSealService, EpochSealService>();
builder.Services.AddScoped<IQuarantineService, QuarantineService>();
builder.Services.AddScoped<ISentinelAuditService, SentinelAuditService>();

// ── İş Mantığı Servisleri ─────────────────────────────────────────
builder.Services.AddScoped<IReportService, PdfReportService>();
builder.Services.AddScoped<IUserContext, HeaderUserContext>();
builder.Services.AddScoped<IUploadService, UploadService>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<IIntegrityDashboardService, IntegrityDashboardService>();

// ── Worker İletişimi ──────────────────────────────────────────────
builder.Services.AddTransient<IWorkerTrigger, WorkerTrigger>();
builder.Services.AddTransient<IFileStorageOptions>(sp =>
    sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<FileStorageOptions>>().Value);

var workerUrl = builder.Configuration["WorkerUrl"] ?? "http://worker:8000";
builder.Services.AddHttpClient("worker", c => c.BaseAddress = new Uri(workerUrl));

// ── API Altyapısı ─────────────────────────────────────────────────
builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new() { Title = "AegisFlow Zero-Trust API", Version = "v2" }));

builder.Services.AddCors(opts =>
    opts.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// ── Middleware Pipeline ───────────────────────────────────────────
app.UseMiddleware<RequestFingerprintMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.MapControllers();
app.Run();
