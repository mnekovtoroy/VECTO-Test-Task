namespace VECTO_Test_Task.Image
{
    public class DummyImageData : IImageData
    {
        public string Id { get; init; }

        public string Data { get; set; }

        public DummyImageData(string id)
        {
            Id = id;
            Data = "DummyImageData";
        }
    }
}
