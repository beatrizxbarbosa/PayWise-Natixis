using System.Diagnostics;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using PayWise.Server.Dtos.FraudEvent;
using PayWise.Server.Dtos.FraudResult;

public class FraudDetectionService
{
    public async Task<List<FraudResultDto>> CheckForFraudAsync(List<FraudEventDto> events)
    {
        var json = JsonSerializer.Serialize(events, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        });


        var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = "python",
                Arguments = "fraud_detector.py",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                RedirectStandardInput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };

        process.Start();

        await process.StandardInput.WriteAsync(json);
        process.StandardInput.Close();

        string output = await process.StandardOutput.ReadToEndAsync();
        string error = await process.StandardError.ReadToEndAsync();

        process.WaitForExit();

        if (!string.IsNullOrWhiteSpace(error))
            throw new Exception($"Fraud detector error: {error}");

        return JsonSerializer.Deserialize<List<FraudResultDto>>(output, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }) ?? new List<FraudResultDto>();

    }
}
