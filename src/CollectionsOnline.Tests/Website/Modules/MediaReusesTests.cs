using System;
using System.IO;
using Nancy;
using Nancy.Testing;
using Raven.Client;
using Raven.Tests.Helpers;
using Shouldly;
using Xunit;

namespace CollectionsOnline.Tests.Website.Modules
{
    public class MediaReusesTests : RavenTestBase
    {
        [Fact]
        public void PostMediaReuses_ReturnsNotFound()
        {
            using (var documentStore = NewDocumentStore())
            {
                var browser = new Browser(new MediaReusesTestBootstrapper(documentStore));

                var result = browser.Post("/mediareuses", with => with.HttpRequest());

                result.StatusCode.ShouldBe(HttpStatusCode.NotFound);
            }
        }

        private class MediaReusesTestBootstrapper : WebsiteBootstrapper
        {
            public MediaReusesTestBootstrapper(IDocumentStore documentStore) : base(documentStore)
            {
            }

            protected override IRootPathProvider RootPathProvider
            {
                get { return new WebsiteRootPathProvider(); }
            }
        }

        private class WebsiteRootPathProvider : IRootPathProvider
        {
            public string GetRootPath()
            {
                return Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\CollectionsOnline.WebSite"));
            }
        }
    }
}
