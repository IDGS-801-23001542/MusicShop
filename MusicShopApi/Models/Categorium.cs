using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MusicShopApi.Models;

public partial class Categorium
{
    public int IdCategoria { get; set; }

    public string Nombre { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}