namespace EyeCare.Api.Models;

/// <summary>
/// Common marker type for persisted domain entities.
///
/// This base type intentionally does NOT declare an "Id" property or shared audit
/// columns. The EyeCare ERD gives entities different primary keys (for example
/// PatientId, DoctorId and the composite (ImageId, ResultNo) key of AIResult), so
/// forcing a common Id would make the model incorrect.
/// </summary>
public abstract class BaseEntity
{
}
