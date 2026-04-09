using ErrorOr;

namespace MyClinic.Handlers.Helpers;

public static class ErrorOrHelpers
{
    public static List<Error> CombineErrors(params IErrorOr[] results)
    {
        var list = new List<Error>();

        foreach (var r in results)
            if (r.IsError)
                list.AddRange(r.Errors!);

        return list;        
    }
}