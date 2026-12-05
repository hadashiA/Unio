using NUnit.Framework;
using Unity.Collections;

namespace Unio.Tests
{
    [TestFixture]
    public class NativeArrayBufferWriterTest
    {
        [Test]
        public void WrittenBuffer()
        {
            using var writer = new NativeArrayBufferWriter<byte>(8, Allocator.Temp);
            var span = writer.GetSpan(2);
            span[0] = (byte)'a';
            span[1] = (byte)'b';
            writer.Advance(2);

            var result = writer.WrittenBuffer;
            Assert.That(result.Length, Is.EqualTo(2));
            Assert.That(result[0], Is.EqualTo((byte)'a'));
            Assert.That(result[1], Is.EqualTo((byte)'b'));
        }

        [Test]
        public void ReallocatePreservesWrittenData()
        {
            // Regression test for https://github.com/hadashiA/Unio/issues/11
            // Expanding after data has been written must copy the old contents
            // into the new buffer.
            using var writer = new NativeArrayBufferWriter<byte>(4, Allocator.Temp);
            var span = writer.GetSpan(4);
            span[0] = (byte)'a';
            span[1] = (byte)'b';
            span[2] = (byte)'c';
            span[3] = (byte)'d';
            writer.Advance(4);

            // Buffer is full (offset == 4, capacity == 4), so this triggers Expand.
            var span2 = writer.GetSpan(2);
            span2[0] = (byte)'e';
            span2[1] = (byte)'f';
            writer.Advance(2);

            var result = writer.WrittenBuffer;
            Assert.That(result.Length, Is.EqualTo(6));
            Assert.That(result[0], Is.EqualTo((byte)'a'));
            Assert.That(result[1], Is.EqualTo((byte)'b'));
            Assert.That(result[2], Is.EqualTo((byte)'c'));
            Assert.That(result[3], Is.EqualTo((byte)'d'));
            Assert.That(result[4], Is.EqualTo((byte)'e'));
            Assert.That(result[5], Is.EqualTo((byte)'f'));
        }

        [Test]
        public void GetMemoryAtOffsetWithNonByteElement()
        {
            // Regression test: the pointer passed to the memory manager must be
            // advanced by `offset` elements, not `offset * sizeof(T)` elements.
            using var writer = new NativeArrayBufferWriter<int>(8, Allocator.Temp);
            var memory = writer.GetMemory(2);
            memory.Span[0] = 100;
            memory.Span[1] = 200;
            writer.Advance(2);

            var memory2 = writer.GetMemory(2);
            memory2.Span[0] = 300;
            memory2.Span[1] = 400;
            writer.Advance(2);

            var result = writer.WrittenBuffer;
            Assert.That(result.Length, Is.EqualTo(4));
            Assert.That(result[0], Is.EqualTo(100));
            Assert.That(result[1], Is.EqualTo(200));
            Assert.That(result[2], Is.EqualTo(300));
            Assert.That(result[3], Is.EqualTo(400));
        }

        [Test]
        public void Reallocate()
        {
            using var writer = new NativeArrayBufferWriter<byte>(2, Allocator.Temp);
            var span = writer.GetSpan(4);
            span[0] = (byte)'a';
            span[1] = (byte)'b';
            span[2] = (byte)'c';
            span[3] = (byte)'d';
            writer.Advance(4);

            var result = writer.WrittenBuffer;
            Assert.That(result.Length, Is.EqualTo(4));
            Assert.That(result[0], Is.EqualTo((byte)'a'));
            Assert.That(result[1], Is.EqualTo((byte)'b'));
            Assert.That(result[2], Is.EqualTo((byte)'c'));
            Assert.That(result[3], Is.EqualTo((byte)'d'));
        }

    }
}
