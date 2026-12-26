using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Tests.Domain
{
    public class TweetTests
    {
        [Fact]
        public void CanBeLiked_WhenTweetContentIsNotNullOrEmpty_ReturnsTrue()
        {
            var tweet = new Tweet("This is a test class"); // arrange

            var canBeLiked = tweet.CanBeLiked(); // Act

            Assert.True(canBeLiked); // Assert
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void CanBeLiked_WhenTweetContentIsNullOrBlankOrEmpty_ReturnsFalse(string content)
        {
            var tweet = new Tweet(content); // arrange
            var canBeLiked = tweet.CanBeLiked(); // Act
            Assert.False(canBeLiked); // Assert
        }

        // ---------- AddContent ----------

        [Fact]
        public void AddContent_WithContentOnly_ReplacesContent()
        {
            var tweet = new Tweet("Old content");

            tweet.AddContent("Updated content");

            Assert.Equal("Updated content", tweet.Content);
        }

        [Fact]
        public void AddContent_WithContentOnly_DoesNotChangeUserId()
        {
            var userId = Guid.NewGuid();
            var tweet = new Tweet(userId, "Old content");

            tweet.AddContent("Updated content");

            Assert.Equal(userId, tweet.UserId);
        }

        [Fact]
        public void AddContent_WithUserIdAndContent_UpdatesBoth()
        {
            var tweet = new Tweet("Old content");
            var userId = Guid.NewGuid();

            tweet.AddContent(userId, "Updated content");

            Assert.Equal(userId, tweet.UserId);
            Assert.Equal("Updated content", tweet.Content);
        }

        // ---------- DescribeRecord ----------

        [Fact]
        public void DescribeRecord_ContainsUserIdAndContent()
        {
            var userId = Guid.NewGuid();
            var tweet = new Tweet(userId, "Hello world");

            var description = tweet.DescribeRecord();

            Assert.Contains($"UserId: {userId}", description);
            Assert.Contains("Content: Hello world", description);
        }

        [Fact]
        public void DescribeRecord_StartsWithBaseRecordDescription()
        {
            var tweet = new Tweet(Guid.NewGuid(), "Hello world");

            // BaseEntity.DescribeRecord() is not overridden here, so we can compare through the base reference
            var baseRecord = ((BaseEntity)tweet).DescribeRecord();
            var description = tweet.DescribeRecord();

            Assert.StartsWith(baseRecord, description);
        }
    }
}
