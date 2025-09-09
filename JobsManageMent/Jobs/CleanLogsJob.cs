using JobsManageMent.Models;
using Microsoft.EntityFrameworkCore;
using Quartz;

namespace JobsManageMent.Jobs
{
    [DisallowConcurrentExecution]
    public class CleanLogsJob : IJob
    {
        private readonly AppDbContext _db;
        public CleanLogsJob(AppDbContext db) => _db = db;

        public async Task Execute(IJobExecutionContext context)
        {
            var cutoff = DateTime.UtcNow.AddDays(-7);
            //var oldLogs = await _db.Set<Log>().Where(l => l.LogDate < cutoff).ToListAsync();
            //_db.Set<Log>().RemoveRange(oldLogs);
            //await _db.SaveChangesAsync();

            //Console.WriteLine($"{oldLogs.Count} Logs deleted at {DateTime.Now}");

            var jobName = context.JobDetail.Key.Name;
            var jobConfig = await _db.Jobs.FirstOrDefaultAsync(j => j.Name == jobName);
            if (jobConfig != null)
            {
                jobConfig.LastRunTime = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
        }
    }

}
