namespace packrat.Models;
using Amazon.S3;
using System;  
using Amazon.S3.Model;
using Amazon.Runtime;
public class blackblaze
{
    public string  keyId     = Environment.GetEnvironmentVariable("B2_KEY_ID");
    public string appKey    = Environment.GetEnvironmentVariable("B2_APP_KEY");
    public string bucket    = "my-bucket-name";
    public string endpoint  = "https://s3.us-west-004.backblazeb2.com"; 
    public string region    = "us-west-004";  
    
    ClientConfig  config = new AmazonS3Config
    {
        ServiceURL = endpoint,
        AuthenticationRegion = region,
        ForcePathStyle = true,
        // Newer SDK versions add checksum headers B2 may reject; only send when required
        RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
        ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED
    };

    
}