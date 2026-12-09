// Copyright © 2026 Miris, Inc. All rights reserved.

using System.Collections.Generic;
using Miris.Runtime;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Miris.Tests.Editor
{
    // Drives MirisStream.ReportStatusChange directly. The stream's GameObject stays inactive, so
    // OnEnable never starts a controller and no native library is needed.
    public class TestMirisStreamEvents
    {
        GameObject m_gameObject;
        MirisStream m_stream;
        List<StreamStatus> m_statusChanges;
        int m_failedCount;

        [SetUp]
        public void SetUp()
        {
            m_gameObject = new GameObject("Miris Stream");
            m_gameObject.SetActive(false);
            m_stream = m_gameObject.AddComponent<MirisStream>();

            m_statusChanges = new List<StreamStatus>();
            m_failedCount = 0;
            m_stream.StatusChanged += (stream, status) => m_statusChanges.Add(status);
            m_stream.Failed += stream => m_failedCount++;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_gameObject);
        }

        [Test]
        public void StatusChangedReportsEachNewStatusOnce()
        {
            m_stream.m_status = StreamStatus.Resolving;
            m_stream.ReportStatusChange();
            m_stream.ReportStatusChange();
            m_stream.m_status = StreamStatus.Loading;
            m_stream.ReportStatusChange();
            m_stream.m_status = StreamStatus.Ready;
            m_stream.ReportStatusChange();

            CollectionAssert.AreEqual(
                new[] { StreamStatus.Resolving, StreamStatus.Loading, StreamStatus.Ready }, m_statusChanges);
            Assert.AreEqual(0, m_failedCount);
        }

        [Test]
        public void UnchangedStatusRaisesNothing()
        {
            m_stream.ReportStatusChange();

            Assert.IsEmpty(m_statusChanges);
        }

        [Test]
        public void EnteringFailedRaisesFailedOnce()
        {
            m_stream.m_status = StreamStatus.Failed;
            m_stream.ReportStatusChange();
            m_stream.ReportStatusChange();

            CollectionAssert.AreEqual(new[] { StreamStatus.Failed }, m_statusChanges);
            Assert.AreEqual(1, m_failedCount);
        }

        [Test]
        public void EventArgumentIsTheRaisingStream()
        {
            MirisStream reported = null;
            m_stream.Failed += stream => reported = stream;

            m_stream.m_status = StreamStatus.Failed;
            m_stream.ReportStatusChange();

            Assert.AreSame(m_stream, reported);
        }

        [Test]
        public void ForceUnloadRaisesNothingByItself()
        {
            int unloadedCount = 0;
            m_stream.Unloaded += stream => unloadedCount++;
            m_stream.m_raisedLoadStarted = true;
            m_stream.m_status = StreamStatus.Ready;
            m_stream.ReportStatusChange();

            m_stream.m_status = StreamStatus.Unknown;
            m_stream.ForceUnload();

            CollectionAssert.AreEqual(new[] { StreamStatus.Ready }, m_statusChanges);
            Assert.AreEqual(0, unloadedCount);

            m_stream.RaiseUnloadEvents();

            CollectionAssert.AreEqual(new[] { StreamStatus.Ready, StreamStatus.Unknown }, m_statusChanges);
            Assert.AreEqual(1, unloadedCount);
        }

        [Test]
        public void UnloadedIsRaisedOncePerLoad()
        {
            int unloadedCount = 0;
            m_stream.Unloaded += stream => unloadedCount++;
            m_stream.m_raisedLoadStarted = true;

            m_stream.RaiseUnloadEvents();
            m_stream.RaiseUnloadEvents();

            Assert.AreEqual(1, unloadedCount);
        }

        [Test]
        public void UnloadWithoutALoadRaisesNothing()
        {
            int unloadedCount = 0;
            m_stream.Unloaded += stream => unloadedCount++;

            m_stream.RaiseUnloadEvents();

            Assert.AreEqual(0, unloadedCount);
        }
    }
}
