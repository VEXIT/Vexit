/*************************************************************
 *
 *  Copyright    : © VEXIT 2025, www.vexit.com
 *  Author       : Vex Tatarevic
 *  Date Created : 2020-06-02  - Initial creation for result interfaces
 *  Date Updated : 2025-10-31 - 
 *
 *************************************************************/

namespace Vexit.Common.Models;

/// <summary>
/// Interface for result objects used in CLI operations.
/// We use double "I" to avoid conflict with Microsoft's IResult.
/// </summary>
public interface IIResult
{
    /// <summary>
    /// Indicates if the operation was successful
    /// </summary>
    bool IsSuccess { get; }

    /// <summary>
    /// Indicates if the operation failed (any failure, including errors)
    /// </summary>
    bool IsFailure { get; }

    /// <summary>
    /// Indicates if the operation failed due to a system error (exception)
    /// </summary>
    bool IsError { get; }

    /// <summary>
    /// Optional message describing the result (success or error)
    /// </summary>
    string? Message { get; }

    /// <summary>
    /// Optional failure code for programmatic failure handling <br />
    /// This could be developer defined FailureCode constant or Exception error code returned from the exception
    /// </summary>
    string? FailureCode { get; }

    /// <summary>
    /// The exception that caused the failure (if any) - This is used for system errors
    /// </summary>
    Exception? Exception { get; }

    /// <summary>
    /// Whether the result has message to print
    /// </summary>
    bool HasMessage { get; }
}

/// <summary>
/// Generic interface for result objects that return data.
/// We use double "I" to avoid conflict with Microsoft's IResult.
/// </summary>
/// <typeparam name="T">The type of data returned on success</typeparam>
public interface IIResult<out T> : IIResult
{
    /// <summary>
    /// The data returned when the operation is successful
    /// </summary>
    T? Data { get; }
}
