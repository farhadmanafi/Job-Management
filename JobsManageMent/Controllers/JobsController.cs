using JobsManageMent.Models;
using Microsoft.AspNetCore.Mvc;
using Quartz;

namespace JobsManageMent.Controllers
{
  
    public class JobsController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IScheduler _scheduler;

        public JobsController(AppDbContext db, ISchedulerFactory schedulerFactory)
        {
            _db = db;
            _scheduler = schedulerFactory.GetScheduler().GetAwaiter().GetResult(); ;
        }

        public IActionResult Index()
        {
            var jobs = _db.Jobs.ToList(); // خواندن از دیتابیس

            return View(jobs);
        }


        [HttpGet]
        public IActionResult GetJobs() => Ok(_db.Jobs.ToList());

        [HttpPost]
        public async Task<IActionResult> UpdateJob([FromBody] JobEntity job)
        {
            var existing = await _db.Jobs.FindAsync(job.Id);
            if (existing == null) return NotFound();

            existing.IsEnabled = job.IsEnabled;
            existing.CronExpression = job.CronExpression;
            //existing.Description = job.Description;
            await _db.SaveChangesAsync();

            try
            {
                var jobKey = new JobKey(existing.Name);

                if (existing.IsEnabled)
                {
                    // JobType داینامیک
                    var jobType = Type.GetType(existing.JobType, throwOnError: true)!;

                    // JobDetail
                    var jobDetail = JobBuilder.Create(jobType)
                        .WithIdentity(jobKey)
                        .StoreDurably()
                        .Build();

                    await _scheduler.AddJob(jobDetail, replace: true);

                    // TriggerKey
                    var triggerKey = new TriggerKey($"{existing.Name}-trigger");

                    // Trigger جدید
                    var newTrigger = TriggerBuilder.Create()
                        .WithIdentity(triggerKey)
                        .ForJob(jobDetail)
                        .WithCronSchedule(existing.CronExpression)
                        .Build();

                    // اگر تریگر قبلی وجود داشت → Reschedule
                    if (await _scheduler.CheckExists(triggerKey))
                    {
                        await _scheduler.RescheduleJob(triggerKey, newTrigger);
                    }
                    else
                    {
                        await _scheduler.ScheduleJob(newTrigger);
                    }
                }
                else
                {
                    // اگر Job غیرفعال شده → پاک شود
                    await _scheduler.DeleteJob(jobKey);
                }

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> RunJobNow(int id)
        {
            var job = await _db.Jobs.FindAsync(id);
            if (job == null) return NotFound();

            var jobKey = new JobKey(job.Name);
            await _scheduler.TriggerJob(jobKey);
            return Ok();
        }
    }

}
