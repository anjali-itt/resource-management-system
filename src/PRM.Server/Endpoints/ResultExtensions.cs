using Microsoft.AspNetCore.Http;
using PRM.Contracts.Common;

namespace PRM.Server.Endpoints;

internal static class ResultExtensions
{
    public static IResult ToHttp(this Result result)
    {
        if (result.IsSuccess) return Results.NoContent();
        return Results.BadRequest(new ApiError(result.Error));
    }

    public static IResult ToHttp<T>(this Result<T> result, Func<T, IResult>? onSuccess = null)
    {
        if (!result.IsSuccess) return Results.BadRequest(new ApiError(result.Error));
        return onSuccess is not null ? onSuccess(result.Value!) : Results.Ok(result.Value);
    }
}
