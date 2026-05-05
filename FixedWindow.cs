class FixedWindowRateLimiter
{
	private readonly int _limit;
	private readonly TimeSpan _windowSize;

	private int _count;
	private DateTime _windowStart;

	public FixedWindowRateLimiter(int limit, TimeSpan windowSize)
	{
		_limit = limit;
		_windowSize = windowSize;
		_windowStart = DateTime.UtcNow;
		_count = 0;
	}

	public bool AllowRequest()
	{
		var now = DateTime.UtcNow;

		// Check if window expired
		if (now - _windowStart >= _windowSize)
		{
			_windowStart = now;
			_count = 0;
		}

		if (_count < _limit)
		{
			_count++;
			return true;
		}

		return false;
	}
}