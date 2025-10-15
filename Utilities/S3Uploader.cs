using System;

namespace MissionPlanner.Utilities
{
    // Sanitized stub: original implementation removed to protect secrets.
    public static class S3Uploader
    {
        public static void Upload(string filePath, string bucket, string keyPrefix = null)
        {
            System.Console.WriteLine(
                "[S3Uploader] Stub called. Upload skipped. file={0}, bucket={1}, prefix={2}",
                filePath, bucket, keyPrefix);
        }
    }
}
