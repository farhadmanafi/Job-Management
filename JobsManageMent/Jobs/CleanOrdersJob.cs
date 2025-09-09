using JobsManageMent.Models;
using Quartz;
using Microsoft.EntityFrameworkCore;

namespace JobsManageMent.Jobs
{
    [DisallowConcurrentExecution]
    public class CleanOrdersJob : IJob
    {
        private readonly AppDbContext _db;
        public CleanOrdersJob(AppDbContext db) => _db = db;

        public async Task Execute(IJobExecutionContext context)
        {
            var cutoff = DateTime.UtcNow.AddMonths(-1);

            // فرض کنید یک جدول Orders دارید
            //var oldOrders = await _db.Set<Order>()
            //    .Where(o => o.CreatedAt < cutoff)
            //    .ToListAsync();

            //_db.Set<Order>().RemoveRange(oldOrders);
            //await _db.SaveChangesAsync();

           // Console.WriteLine($"{oldOrders.Count} Orders deleted at {DateTime.Now}");

            // Update LastRunTime در جدول مدیریت Job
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
