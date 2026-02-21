using Business.Abstract;
using Business.Concrete;
using Core.Utilities.BackgroundService;
using Core.Utilities.Chaching.Redis.Abstract;
using Core.Utilities.Chaching.Redis.Concrete;
using Core.Utilities.MailService;
using DataAccess.Abstarct;
using DataAccess.Concrete;
using DataAccess.Context;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.EntityFrameworkCore;
using WebAPI.Extensions;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.


builder.Services.AddControllers();
builder.Services.AddScoped<IProductDal, EfProductDal>();
builder.Services.AddScoped<IProductService, ProductManager>();
builder.Services.AddSingleton<ICacheManager,RedisCacheService>();
builder.Services.AddScoped<IOrderDal, EfOrderDal>();
builder.Services.AddScoped<IOrderDetailDal, EfOrderDetailDal>();
builder.Services.AddScoped<IOrderService, OrderManager>();
builder.Services.AddScoped<IBackgroundJobService, BackgroundJobService>();
builder.Services.AddScoped<IOrderMailJob, OrderMailJob>();
builder.Services.AddScoped<IBackgroundJobService, BackgroundJobService>();
builder.Services.AddHangfireServices(builder.Configuration);
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddDbContext<MyContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration["ConnectionStrings:DefaultConnection"]
    );
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

builder.Services.AddHangfire(config =>
{
    config.UsePostgreSqlStorage(builder.Configuration["ConnectionStrings:DefaultConnection"]);
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHangfireDashboardUI();

JobsStartup.Register();

app.UseAuthorization();

app.MapControllers();

app.Run();
