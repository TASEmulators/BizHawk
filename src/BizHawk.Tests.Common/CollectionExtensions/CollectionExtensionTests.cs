using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

using BizHawk.Common.CollectionExtensions;

using CE = BizHawk.Common.CollectionExtensions.CollectionExtensions;

namespace BizHawk.Tests.Common.CollectionExtensions
{
	[TestClass]
	public class CollectionExtensionTests
	{
		/// <summary>there isn't really an <see cref="IList{T}"/> implementor which isn't <see cref="List{T}"/> and isn't immutable... so I made one</summary>
		private readonly struct ListImpl : IList<int>
		{
			private readonly IList<int> _wrapped;

			public int Count => _wrapped.Count;

			public bool IsReadOnly => false;

			public ListImpl(params int[] init) => _wrapped = new List<int>(init);

			public readonly int this[int index]
			{
				get => _wrapped[index];
				set => throw new NotImplementedException();
			}

			public readonly void Add(int item) => throw new NotImplementedException();

			public readonly void Clear() => throw new NotImplementedException();

			public readonly bool Contains(int item) => throw new NotImplementedException();

			public readonly void CopyTo(int[] array, int arrayIndex) => throw new NotImplementedException();

			public readonly IEnumerator<int> GetEnumerator() => throw new NotImplementedException();

			IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

			public readonly int IndexOf(int item) => throw new NotImplementedException();

			public readonly void Insert(int index, int item) => throw new NotImplementedException();

			public readonly bool Remove(int item) => throw new NotImplementedException();

			public readonly void RemoveAt(int index) => _wrapped.RemoveAt(index);
		}

		[TestMethod]
		public void TestAddRange()
		{
			List<int> a = new(new[] { 1, 2 });
			CE.AddRange(a, new[] { 3, 4 });
			Assert.AreEqual(4, a.Count, nameof(CE.AddRange) + " failed on List<int>");

			SortedSet<int> b = new(new[] { 1, 2 });
			b.AddRange(new[] { 3, 4 });
			Assert.AreEqual(4, b.Count, nameof(CE.AddRange) + " failed on (ICollection<int> not List<int>)");
		}

		[DataRow(new int[] {}, "")]
		[DataRow(new int[] { 1 }, "1")]
		[DataRow(new int[] { 1, 2, 4 }, "1,2;4")]
		[DataRow(new int[] { 1, 4, 5, 8, 9 }, "1;4,5;8,9")]
		[DataRow(new int[] { -1, 0, 1 }, "-1,0,1")]
		[TestMethod]
		public void TestChunkConsecutive(int[] numbers, string expectedStr)
			=> Assert.AreEqual(
				expectedStr,
				string.Join(';', numbers.ChunkConsecutive().Select(
					static range => string.Join(',', Enumerable.Range(start: range.Start, count: range.Count)))));

#if !NET6_0_OR_GREATER
		[TestMethod]
		public void TestChunk()
			=> CollectionAssert.AreEqual(
				new[] { "1234", "5678", "910" },
				CE.Chunk(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, 4).Select(static a => string.Concat(a)).ToArray(),
				"simple test of ints as decimal strings"); // since it's a BCL backport
#endif

		[TestMethod]
		public void TestConcatArray()
		{
			var a123 = new[] { 1, 2, 3 };
			var a456 = new[] { 4, 5, 6 };
			CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6 }, a123.ConcatArray(a456), "[1,2,3]cat[4,5,6]");
			Assert.AreSame(a123, a123.ConcatArray(Array.Empty<int>()), "[1,2,3]cat[]");
			Assert.AreSame(a456, Array.Empty<int>().ConcatArray(a456), "[]cat[4,5,6]");
			CollectionAssert.That.IsEmpty(Array.Empty<int>().ConcatArray(Array.Empty<int>()), "[]cat[]");
		}

		[TestMethod]
		public void TestConcatArrays()
		{
			CollectionAssert.AreEqual(
				new[] { 1, 2, 3, 4, 5, 6 },
				CE.ConcatArrays([ [ 1, 2 ], [ 3 ], [ ], [ 4, 5, 6 ] ]),
				"array");
			CollectionAssert.AreEqual(
				new[] { 1, 2, 3, 4, 5, 6 },
				CE.ConcatArrays([ new ArraySegment<int>([ 1, 2 ]), new ArraySegment<int>([ 3 ]), new([ ]), new ArraySegment<int>([ 4, 5, 6 ]) ]),
				"ArraySegment");
		}

		[TestMethod]
		public void TestDefaultUnlessSingleton()
		{
			Assert.AreEqual("def", Enumerable.Empty<string>().DefaultUnlessSingleton("def"), "[ ].DefaultUnlessSingleton(\"def\")");
			Assert.AreEqual("A", new[] { "A" }.DefaultUnlessSingleton("def"), "[ \"A\" ].DefaultUnlessSingleton(\"def\")");
			Assert.AreEqual("def", new[] { "A", "B" }.DefaultUnlessSingleton("def"), "[ \"A\", \"B\" ].DefaultUnlessSingleton(\"def\")");

			Assert.AreEqual(99, Enumerable.Empty<int>().DefaultUnlessSingleton(99), "[ ].DefaultUnlessSingleton(99)");
			Assert.AreEqual(1, new[] { 1 }.DefaultUnlessSingleton(99), "[ 1 ].DefaultUnlessSingleton(99)");
			Assert.AreEqual(99, new[] { 1, 2 }.DefaultUnlessSingleton(99), "[ 1, 2 ].DefaultUnlessSingleton(99)");

#pragma warning disable RS0030 // doesn't matter if these change between test suite runs
			var aGuid = Guid.NewGuid();
			var anotherGuid = Guid.NewGuid();
#pragma warning restore RS0030
			Assert.AreEqual(Guid.Empty, Enumerable.Empty<Guid>().DefaultUnlessSingleton(Guid.Empty), "[ ].DefaultUnlessSingleton(Guid.Empty)");
			Assert.AreEqual(aGuid, new[] { aGuid }.DefaultUnlessSingleton(Guid.Empty), "[ Guid(1) ].DefaultUnlessSingleton(Guid.Empty)");
			Assert.AreEqual(Guid.Empty, new[] { aGuid, anotherGuid }.DefaultUnlessSingleton(Guid.Empty), "[ Guid(1), Guid(2) ].DefaultUnlessSingleton(Guid.Empty)");
		}

		[TestMethod]
		public void TestFirstOrExplicitDefault()
		{
			Assert.AreEqual("def", Enumerable.Empty<string>().FirstOrDefault(defaultValue: "def"), "[ ].FirstOrDefault(\"def\")");
			Assert.AreEqual("A", new[] { "A" }.FirstOrDefault(defaultValue: "def"), "[ \"A\" ].FirstOrDefault(\"def\")");
			Assert.AreEqual("A", new[] { "A", "B" }.FirstOrDefault(defaultValue: "def"), "[ \"A\", \"B\" ].FirstOrDefault(\"def\")");
			Assert.AreEqual("def", new[] { "A", "B" }.FirstOrDefault(static s => s.Length % 2 is 0, defaultValue: "def"), "[ \"A\", \"B\" ].FirstOrDefault(isEvenLength, \"def\")");

			Assert.AreEqual(99, Enumerable.Empty<int>().FirstOrDefault(defaultValue: 99), "[ ].FirstOrDefault(99)");
			Assert.AreEqual(1, new[] { 1 }.FirstOrDefault(defaultValue: 99), "[ 1 ].FirstOrDefault(99)");
			Assert.AreEqual(1, new[] { 1, 2 }.FirstOrDefault(defaultValue: 99), "[ 1, 2 ].FirstOrDefault(99)");
			Assert.AreEqual(2, new[] { 1, 2 }.FirstOrDefault(static n => n % 2 is 0, defaultValue: 99), "[ 1, 2 ].FirstOrDefault(isEven, 99)");
		}

		[TestMethod]
		public void TestLowerBoundBinarySearch()
		{
			List<string> a = new(new[] { "a", "abc", "abcde", "abcdef", "abcdefg" });
			Assert.AreEqual(-1, a.LowerBoundBinarySearch(static s => s.Length, 0), "length 0");
			Assert.AreEqual(0, a.LowerBoundBinarySearch(static s => s.Length, 1), "length 1");
			Assert.AreEqual(1, a.LowerBoundBinarySearch(static s => s.Length, 4), "length 4");
			Assert.AreEqual(2, a.LowerBoundBinarySearch(static s => s.Length, 5), "length 5");
			Assert.AreEqual(4, a.LowerBoundBinarySearch(static s => s.Length, 7), "length 7");
			Assert.AreEqual(4, a.LowerBoundBinarySearch(static s => s.Length, 8), "length 8");

			List<int> emptyList = new List<int>();
			Assert.AreEqual(-1, emptyList.LowerBoundBinarySearch(static i => i, 13), "none of value 13");
		}

		[TestMethod]
		public void TestBinarySearchExtension()
		{
			List<string> testList = new(new[] { "a", "abc", "abcdef" });
			_ = Assert.Throws<InvalidOperationException>(
				() => testList.BinarySearch(static s => s.Length, 4),
				"none of length 4");
			_ = Assert.Throws<InvalidOperationException>(
				() => testList.BinarySearch(static s => s.Length, 7),
				"none of length 7");
			Assert.AreEqual("abc", testList.BinarySearch(static s => s.Length, 3), "find element of length 3");

			List<int> emptyList = new List<int>();
			_ = Assert.Throws<InvalidOperationException>(
				() => emptyList.BinarySearch(i => i, 15),
				"empty receiver");
		}

		[TestMethod]
		public void TestRemoveAll()
		{
			static bool Predicate(int i) => 2 <= i && i <= 3;

			List<int> a = new(new[] { 1, 2, 3, 4 });
			CE.RemoveAll(a, Predicate);
			Assert.AreEqual(2, a.Count, nameof(CE.RemoveAll) + " failed on List<int>");

			ListImpl b = new(1, 2, 3, 4);
			b.RemoveAll(Predicate);
			Assert.AreEqual(2, b.Count, nameof(CE.RemoveAll) + " failed on (IList<int> not List<int>)");

			SortedSet<int> c = new(new[] { 1, 2, 3, 4 });
			c.RemoveAll(Predicate);
			Assert.AreEqual(2, c.Count, nameof(CE.RemoveAll) + " failed on (ICollection<int> not IList<int>)");
		}

		[DataRow(new bool[0], null)]
		[DataRow(new bool[] { true }, true)]
		[DataRow(new bool[] { false }, false)]
		[DataRow(new bool[] { true, true }, true)]
		[DataRow(new bool[] { false, false }, false)]
		[DataRow(new bool[] { true, false }, null)]
		[DataRow(new bool[] { false, true }, null)]
		[TestMethod]
		public void TestUnanimity(bool[] array, bool? expected)
		{
			Assert.AreEqual(expected, ((ISet<bool>) array.ToHashSet()).Unanimity(), "ISet");
			Assert.AreEqual(expected, array.Unanimity(), "Span");
			Assert.AreEqual(expected, array.ToList().Unanimity(), "List");
			Assert.AreEqual(expected, ImmutableArray.Create(array).Unanimity(), "IROColl not List");
		}

		[TestMethod]
		public void TestWhereNotNull()
		{
			CollectionAssert.AreEqual(
				new[] { "A", "B", "D", "F" },
				new[] { "A", "B", null, "D", null, "F" }.WhereNotNull().ToArray(),
				"string?[]");
			CollectionAssert.AreEqual(
				new[] { 1, 2, 4, 6 },
				new int?[] { 1, 2, null, 4, null, 6 }.WhereNotNullValT().ToArray(),
				"int?[]");
			CollectionAssert.AreEqual(
				new List<string> { "A", "B", "D", "F" },
				new List<string?> { "A", "B", null, "D", null, "F" }.WhereNotNull().ToList(),
				"List<string?>");
			CollectionAssert.AreEqual(
				new List<int> { 1, 2, 4, 6 },
				new List<int?> { 1, 2, null, 4, null, 6 }.WhereNotNullValT().ToList(),
				"List<int?>");

			// and check it doesn't choke on empty input, and that it doesn't return null I guess
			Assert.IsEmpty(Array.Empty<string?>().WhereNotNull().ToArray(), "empty string?[]");
			Assert.IsEmpty(Array.Empty<int?>().WhereNotNullValT().ToArray(), "empty int?[]");
			Assert.IsEmpty(new List<string?>().WhereNotNull().ToList(), "empty List<string?>");
			Assert.IsEmpty(new List<int?>().WhereNotNullValT().ToList(), "empty List<int?>");
		}
	}
}
