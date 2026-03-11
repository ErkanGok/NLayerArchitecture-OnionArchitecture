using App.Domain.Options;
using Microsoft.AspNetCore.Diagnostics;

namespace App.APINew.ExceptionHandlers;

public class CriticalExceptionHandler: IExceptionHandler
{
	public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
	{
		if(exception is CriticalException)
		{
			Console.WriteLine("Hata ile SMS Gönderildi.");
		}
		return ValueTask.FromResult(false);
	}
}

