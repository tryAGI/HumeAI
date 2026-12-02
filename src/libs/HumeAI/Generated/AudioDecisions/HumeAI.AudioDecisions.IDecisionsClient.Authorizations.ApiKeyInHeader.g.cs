
#nullable enable

namespace HumeAI.AudioDecisions
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// Authorize using ApiKey authentication.
        /// </summary>
        /// <param name="apiKey"></param>

        public void AuthorizeUsingApiKeyInHeader(
            string apiKey);
    }
}