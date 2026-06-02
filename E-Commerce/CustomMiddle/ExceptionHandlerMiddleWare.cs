using System.Net.NetworkInformation;
using System.Threading.Tasks;
using Domain.Models.Exceptions;
using Microsoft.AspNetCore.Http;
using Shared.ErrorsModels;

namespace E_Commerce.CustomMiddle
{
	public class ExceptionHandlerMiddleWare
	{
		private readonly RequestDelegate _next;
		private readonly ILogger <ExceptionHandlerMiddleWare> _logger;

		public ExceptionHandlerMiddleWare(RequestDelegate next, ILogger<ExceptionHandlerMiddleWare>  logger)
		{
			this._next = next;
			this._logger = logger;
		}

		public async Task Invoke(HttpContext Context)
		{
			try
			{
				await _next.Invoke(Context);
				await HandleExceptionAsync(Context);

			}
			catch (Exception ex)
			{
				_logger.LogError(ex.Message);

				await HandleNotFoundEXception(Context, ex);

			}
		}

		private static async Task HandleNotFoundEXception(HttpContext Context, Exception ex)
		{
			Context.Response.StatusCode = ex switch
			{
				NotFoundException => StatusCodes.Status404NotFound,
				_ => StatusCodes.Status500InternalServerError
			};



			var Response = new ErrorToReturn()
			{
				StatusCode = Context.Response.StatusCode,
				ErrorMessage = ex.Message
			};


			await Context.Response.WriteAsJsonAsync(Response);
		}

		private static async Task HandleExceptionAsync(HttpContext Context)
		{
			if (Context.Response.StatusCode == StatusCodes.Status404NotFound)
			{

				var Respone = new ErrorToReturn()
				{
					StatusCode = StatusCodes.Status404NotFound,
					ErrorMessage = $"end point {Context.Request.Path} was not found!!"

				};

				await Context.Response.WriteAsJsonAsync(Respone);
			}
		}
	}
}
