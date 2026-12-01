using System.ComponentModel.DataAnnotations;

namespace Api.Models;

public class SetStockRequest
{
    [Range(0, int.MaxValue)]
    public int AvailableStock { get; set; }
}
