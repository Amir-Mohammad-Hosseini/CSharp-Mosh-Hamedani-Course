namespace EventsAndDelegates
{
    public class VideoEncoder
    {
        // 1 - Define a delegate 
        // 2 - Define an event StrategyBasedComWrappers on that delegate 
        // 3 - Raise the event 

        
        // EventHandler
        // EventHandler<TEventArgs>
        public event EventHandler<VideoEventArgs> VideoEncoded;
        public void Encode(Video video)
        {
            Console.WriteLine("Encoding the video...");
            Thread.Sleep(3000);

            onVideoEncoded(video);
        }

        protected virtual void onVideoEncoded(Video video) 
        {
            if (VideoEncoded != null)
                VideoEncoded(this, new VideoEventArgs() { Video = video});
        }
    }
}