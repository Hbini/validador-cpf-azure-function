using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Newtonsoft.Json;

public static class ValidarCPF
{
    [FunctionName("ValidarCPF")]
    public static IActionResult Run(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = null)]
        HttpRequest req,
        ILogger log)
    {
        log.LogInformation("Validando CPF...");
        
        var requestBody = new StreamReader(req.Body).ReadToEndAsync().Result;
        dynamic data = JsonConvert.DeserializeObject(requestBody);
        string cpf = data?.cpf;
        
        bool isValid = IsCPFValid(cpf);
        
        return new OkObjectResult(new { cpf = cpf, valido = isValid });
    }
    
    private static bool IsCPFValid(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf)) return false;
        cpf = cpf.Replace(".", "").Replace("-", "");
        if (cpf.Length != 11) return false;
        if (!long.TryParse(cpf, out _)) return false;
        
        int sum = 0, remainder;
        for (int i = 1; i <= 9; i++)
            sum += int.Parse(cpf[i - 1].ToString()) * (11 - i);
        
        remainder = (sum * 10) % 11;
        if (remainder == 10 || remainder == 11) remainder = 0;
        if (remainder != int.Parse(cpf[9].ToString())) return false;
        
        sum = 0;
        for (int i = 1; i <= 10; i++)
            sum += int.Parse(cpf[i - 1].ToString()) * (12 - i);
        
        remainder = (sum * 10) % 11;
        if (remainder == 10 || remainder == 11) remainder = 0;
        if (remainder != int.Parse(cpf[10].ToString())) return false;
        
        return true;
    }
}
