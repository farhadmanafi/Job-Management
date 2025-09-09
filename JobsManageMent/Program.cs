using JobsManageMent.Jobs;
using JobsManageMent.Models;
using Microsoft.EntityFrameworkCore;
using Quartz;

using Microsoft.EntityFrameworkCore;

using Quartz;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddQuartz(q =>
{
    q.UseMicrosoftDependencyInjectionJobFactory();
});

builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

// Controllers
builder.Services.AddControllersWithViews();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var schedulerFactory = scope.ServiceProvider.GetRequiredService<ISchedulerFactory>();
    var scheduler = await schedulerFactory.GetScheduler();

    var jobs = db.Jobs.Where(j => j.IsEnabled).ToList();

    foreach (var job in jobs)
    {
        // Type داینامیک
        Type jobType = Type.GetType(job.JobType, throwOnError: true)!;

        // JobDetail
        var jobDetail = JobBuilder.Create(jobType)
            .WithIdentity(job.Name)
            .Build();

        // Trigger
        var trigger = TriggerBuilder.Create()
            .ForJob(jobDetail)
            .WithIdentity($"{job.Name}-trigger")
            .WithCronSchedule(job.CronExpression)
            .Build();

        await scheduler.ScheduleJob(jobDetail, trigger);
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
