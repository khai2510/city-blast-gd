// U-147.1: monotonic boot clock wrapper for iOS.
// Avoids IL2CPP DllImport declaration clash with Apple's <time.h> clock_gettime_nsec_np(clockid_t).
#include <stdint.h>
#include <time.h>

extern "C" {

int64_t CBBootSeconds(void)
{
    return (int64_t)(clock_gettime_nsec_np(CLOCK_MONOTONIC_RAW) / 1000000000ULL);
}

}
