using System;
using System.Threading.Tasks;

namespace Project.Bll.ExceptionHandling
{
    public static class ExceptionHandler
    {
        public static async Task<T> ExecuteAsync<T>(Func<Task<T>> operation)
        {
            try
            {
                return await operation();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"HATA: {ex.Message}");
                throw;
            }
        }

        public static async Task ExecuteAsync(Func<Task> operation)
        {
            try
            {
                await operation();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"HATA: {ex.Message}");
                throw;
            }
        }

        public static T Execute<T>(Func<T> operation)
        {
            try
            {
                return operation();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"HATA: {ex.Message}");
                throw;
            }
        }
    }
}





