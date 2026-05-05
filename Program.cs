// Normal Test
var limiter = new FixedWindowRateLimiter(3, TimeSpan.FromSeconds(10));

for (int i = 1; i <= 1000; i++)
{
	Console.WriteLine($"Request {i}: {limiter.AllowRequest()}");
}

// Add Timing Test
// var limiter = new FixedWindowRateLimiter(3, TimeSpan.FromSeconds(5));

// for (int i = 1; i <= 3; i++)
// {
// 	Console.WriteLine($"Request {i}: {limiter.AllowRequest()}");
// }

// // Wait for window reset
// Thread.Sleep(6000);

// Console.WriteLine("After window reset:");
// Console.WriteLine(limiter.AllowRequest());