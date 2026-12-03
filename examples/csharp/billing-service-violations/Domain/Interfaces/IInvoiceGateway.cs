// expect: SOL007
// A reader that only needs Find() still depends on exports, emails and archiving.
using System.Collections.Generic;

namespace Billing.Domain.Interfaces;

public interface IInvoiceGateway
{
    object? Find(string id);

    IReadOnlyList<object> FindAll();

    void Save(object invoice);

    void Delete(string id);

    string ExportCsv();

    byte[] ExportPdf(string id);

    void Email(string id, string to);

    void Archive(string id);
}
