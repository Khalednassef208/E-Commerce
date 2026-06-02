using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Service_Abstraction;

namespace Presentation
{
	internal class CasheAttribute(int  DurationInSeconds = 90): ActionFilterAttribute
	{


		public override async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
		{

			// Create cashe key 
			string CasheKey = CreateCasheKey(context.HttpContext.Request);

			var CasheService = context.HttpContext.RequestServices.GetRequiredService<ICasheService>();
			var CasheValue =   await CasheService.GetCashe(CasheKey);

			if (CasheValue is not null)
			{
				context.Result = new ContentResult()
				{

					Content= CasheValue, 
					ContentType= "application/json",
				};
			}
			var executedResult=  await next.Invoke();
			if (executedResult.Result is OkObjectResult  result)
			{
			  await	CasheService.SetCashe(CasheKey, result.Value, TimeSpan.FromSeconds(DurationInSeconds));
			} 

		}

		private string CreateCasheKey(HttpRequest request)
		{
			
			StringBuilder sb = new StringBuilder();
			sb.Append((request.Path));
			foreach(var item in request.Query.OrderBy(a => a.Key))
			{
				sb.Append($"{item.Key}={item.Value}$");
			}

			return sb.ToString();
		}
	}
}
