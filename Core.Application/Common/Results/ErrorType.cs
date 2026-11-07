//namespace Core.Application.Common.Enums;
//public enum ErrorType
//{
//    Validation,
//    NotFound,
//    Conflict,
//    Forbidden,
//    Unauthorized,
//    Failure,
//    Cancelled, 
//    Unexpected
//}
namespace Core.Application.Common.Enums;
public enum ErrorType
{
    None = 0,
    Validation,
    NotFound,
    Conflict,
    Unauthorized,   // 401: هویت مشخص نیست
    Forbidden,      // 403: هویت مشخص است ولی دسترسی ندارد
    Cancelled,
    Unexpected
}