using Xunit;

// Disable parallel execution across test collections so that the shared
// WebApplicationFactory (and its in-process rate limiter / circuit breaker)
// is not exercised concurrently from multiple threads.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
