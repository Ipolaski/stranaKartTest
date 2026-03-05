namespace StranaKart.Domain.Entities
{
    /// <summary>
    /// Координаты расположения по карте.
    /// </summary>
    public class Coordinates
    {
        /// <summary>
        /// Долгота
        /// </summary>
        public double Latitude { get; set; }

        /// <summary>
        /// Ширина
        /// </summary>
        public double Longitude { get; set; }
    }
}
