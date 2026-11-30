namespace EdgeWatchPlatform.API.Traceability.Domain.Model.ValueObjects;

/// <summary>Result of comparing the service life reached in the field with the PCR target (ACHIEVED, PREMATURE_FAILURE, NOT_EVALUABLE).</summary>
public enum PcrOutcome { Achieved, PrematureFailure, NotEvaluable }
