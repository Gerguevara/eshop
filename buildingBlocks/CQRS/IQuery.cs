using System;

namespace BuildingBlocks.CQRS;

using MediatR;

/// <summary>
/// Defines a contract for query operations that return a non-null response.
/// </summary>
/// <typeparam name="TResponse">
/// The type of response returned by the query. Must be a non-nullable reference or value type.
/// </typeparam>
/// <remarks>
/// This interface inherits from IRequest{TResponse} to integrate with the MediatR library,
/// enabling query handling through the CQRS pattern.
/// The 'out' keyword indicates covariance, allowing derived types to be returned.
/// The 'notnull' constraint ensures the response is never null.
/// </remarks>
public interface IQuery<out TResponse> : IRequest<TResponse>
    where TResponse : notnull
{

}
