namespace WebApplication1.Application.Services;

public interface ITableLookupService
{
    TableLookupResult GetValues(decimal h, decimal d);
}
