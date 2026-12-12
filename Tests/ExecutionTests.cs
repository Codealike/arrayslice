using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Xunit;
using AssemblyToProcess;

namespace Tests
{
    public class ExecutionTests : WeaverBase
    {
        [Fact]
        public void Reduce()
        {
            double[] data = new double[1024 * 4096];

            for (int i = 0; i < data.Length; i++)
                data[i] = 1;
            var withArrays = ReduceExample.WithArrays(data);

            for (int i = 0; i < data.Length; i++)
                data[i] = 1;
            double withSlices = ReduceExample.WithSlices(data);

            for (int i = 0; i < data.Length; i++)
                data[i] = 1;
            double withRecursiveSlices = ReduceExample.RecursiveWithSlices(data);

            for (int i = 0; i < data.Length; i++)
                data[i] = 1;
            double withSlicesWithoutOptimization = ReduceExample.WithSlicesNoOptimization(data);

            Assert.Equal(withArrays, withSlices);
            Assert.Equal(withSlices, withRecursiveSlices);
            Assert.Equal(withSlices, withSlicesWithoutOptimization);

            Console.WriteLine("Timings are not representative when run in debug mode or under tests.");
        } 

        [Fact]
        public void ZeroOffsetParameter()
        {
            var data = new float[100];
            for (int i = 0; i < data.Length; i++)
                data[i] = i;

            var slice = new ArraySlice<float>(data, 0, 5);
            new CoreFunctionality().AccessAsParameter(slice);

            for (int i = 0; i < 4; i++)
                Assert.Equal(2f, data[i]);

            Assert.Equal(4f, data[4]);
            Assert.Equal(5f, data[5]);
        }

        [Fact]
        public void NonZeroOffsetParameter()
        {
            var data = new float[100];
            for (int i = 0; i < data.Length; i++)
                data[i] = i;

            var slice = new ArraySlice<float>(data, 10, 5);
            new CoreFunctionality().AccessAsParameter(slice);

            for (int i = 0; i < 10; i++)
                Assert.Equal((float)i, data[i]);

            for (int i = 10; i < 14; i++)
                Assert.Equal(2f, data[i]);

            Assert.Equal(14f, data[14]);
        }

        [Fact]
        public void ZeroOffsetMultipleParameters()
        {
            var getData = new float[100];
            var setData = new float[100];
            for (int i = 0; i < getData.Length; i++)
                getData[i] = i;

            new CoreFunctionality().MultipleParameters(
                new ArraySlice<float>(getData, 0, 4),
                new ArraySlice<float>(setData, 0, 4));

            for (int i = 0; i < 4; i++)
                Assert.Equal((float)i, setData[i]);

            Assert.Equal(0f, setData[4]);
        }
    }
}
