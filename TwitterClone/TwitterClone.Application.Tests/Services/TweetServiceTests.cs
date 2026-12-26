using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Services;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Tests.Services
{
    public class TweetServiceTests
    {
        private readonly Mock<ITweetRepository> _tweetRepository = new();
        private readonly Mock<IUserRepository> _userRepository = new();
        private readonly Mock<ILikeRepository> _likeRepository = new();
        private readonly Mock<IBookmarkRepository> _bookmarkRepository = new();
        private readonly Mock<IRetweetRepository> _retweetRepository = new();

        private readonly TweetService _service;

        public TweetServiceTests()
        {
            _service = new TweetService(
                _tweetRepository.Object,
                _userRepository.Object,
                _likeRepository.Object,
                _bookmarkRepository.Object,
                _retweetRepository.Object);
        }

        // ================= CreateTweet =================

        [Fact]
        public void CreateTweet_WhenContentIsValid_ReturnsTweet()
        {
            var user = new User();
            _userRepository.Setup(r => r.GetUserById(user.Id)).Returns(user);
            _tweetRepository.Setup(r => r.AddTweet(It.IsAny<Tweet>())).Returns<Tweet>(t => t);
            var dto = new CreateTweetDto { UserId = user.Id, Content = "Hello" }; // arrange

            var result = _service.CreateTweet(dto); // Act

            Assert.NotNull(result); // Assert
            Assert.Equal("Hello", result.Content);
        }

        [Fact]
        public void CreateTweet_WhenContentIsEmpty_ReturnsNull()
        {
            var dto = new CreateTweetDto { UserId = Guid.NewGuid(), Content = "" }; // arrange

            var result = _service.CreateTweet(dto); // Act

            Assert.Null(result); // Assert
        }

        [Fact]
        public void CreateTweet_WhenContentIsTooLong_ReturnsNull()
        {
            var longContent = new string('a', Tweet.MaxContentLength + 1);
            var dto = new CreateTweetDto { UserId = Guid.NewGuid(), Content = longContent }; // arrange

            var result = _service.CreateTweet(dto); // Act

            Assert.Null(result); // Assert
        }

        [Fact]
        public void CreateTweet_WhenUserDoesNotExist_ReturnsNull()
        {
            var userId = Guid.NewGuid();
            _userRepository.Setup(r => r.GetUserById(userId)).Returns((User?)null);
            var dto = new CreateTweetDto { UserId = userId, Content = "Hello" }; // arrange

            var result = _service.CreateTweet(dto); // Act

            Assert.Null(result); // Assert
        }

        // ================= GetTweetById =================

        [Fact]
        public void GetTweetById_WhenTweetExists_ReturnsTweet()
        {
            var tweet = new Tweet(Guid.NewGuid(), "Hello");
            _tweetRepository.Setup(r => r.GetTweetById(tweet.Id)).Returns(tweet); // arrange

            var result = _service.GetTweetById(tweet.Id); // Act

            Assert.NotNull(result); // Assert
            Assert.Equal("Hello", result.Content);
        }

        [Fact]
        public void GetTweetById_WhenTweetDoesNotExist_ReturnsNull()
        {
            var id = Guid.NewGuid();
            _tweetRepository.Setup(r => r.GetTweetById(id)).Returns((Tweet?)null); // arrange

            var result = _service.GetTweetById(id); // Act

            Assert.Null(result); // Assert
        }

        // ================= GetTweets =================

        [Fact]
        public void GetTweets_WhenUserIdIsNull_ReturnsAllTweets()
        {
            var tweets = new List<Tweet>
            {
                new Tweet(Guid.NewGuid(), "first"),
                new Tweet(Guid.NewGuid(), "second")
            };
            _tweetRepository.Setup(r => r.GetTweets()).Returns(tweets); // arrange

            var result = _service.GetTweets(null); // Act

            Assert.Equal(2, result.Count); // Assert
        }

        [Fact]
        public void GetTweets_WhenUserIdIsGiven_ReturnsOnlyThatUsersTweets()
        {
            var userId = Guid.NewGuid();
            var tweets = new List<Tweet> { new Tweet(userId, "mine") };
            _tweetRepository.Setup(r => r.GetTweetsByUserId(userId)).Returns(tweets); // arrange

            var result = _service.GetTweets(userId); // Act

            Assert.Single(result); // Assert
        }

        // ================= UpdateTweet =================

        [Fact]
        public void UpdateTweet_WhenContentIsValid_ChangesContent()
        {
            var tweet = new Tweet(Guid.NewGuid(), "Old");
            _tweetRepository.Setup(r => r.GetTweetById(tweet.Id)).Returns(tweet);
            var dto = new UpdateTweetDto { Content = "New" }; // arrange

            var result = _service.UpdateTweet(tweet.Id, dto); // Act

            Assert.NotNull(result); // Assert
            Assert.Equal("New", result.Content);
        }

        [Fact]
        public void UpdateTweet_WhenContentIsEmpty_ReturnsNull()
        {
            var tweet = new Tweet(Guid.NewGuid(), "Old");
            _tweetRepository.Setup(r => r.GetTweetById(tweet.Id)).Returns(tweet);
            var dto = new UpdateTweetDto { Content = "" }; // arrange

            var result = _service.UpdateTweet(tweet.Id, dto); // Act

            Assert.Null(result); // Assert
        }

        [Fact]
        public void UpdateTweet_WhenTweetDoesNotExist_ReturnsNull()
        {
            var id = Guid.NewGuid();
            _tweetRepository.Setup(r => r.GetTweetById(id)).Returns((Tweet?)null);
            var dto = new UpdateTweetDto { Content = "New" }; // arrange

            var result = _service.UpdateTweet(id, dto); // Act

            Assert.Null(result); // Assert
        }

        // ================= DeleteTweet =================

        [Fact]
        public void DeleteTweet_WhenTweetExists_ReturnsTrue()
        {
            var tweet = new Tweet(Guid.NewGuid(), "Hello");
            _tweetRepository.Setup(r => r.GetTweetById(tweet.Id)).Returns(tweet);
            _tweetRepository.Setup(r => r.DeleteTweet(tweet)).Returns(true); // arrange

            var result = _service.DeleteTweet(tweet.Id); // Act

            Assert.True(result); // Assert
        }

        [Fact]
        public void DeleteTweet_WhenTweetDoesNotExist_ReturnsFalse()
        {
            var id = Guid.NewGuid();
            _tweetRepository.Setup(r => r.GetTweetById(id)).Returns((Tweet?)null); // arrange

            var result = _service.DeleteTweet(id); // Act

            Assert.False(result); // Assert
        }
    }
}
