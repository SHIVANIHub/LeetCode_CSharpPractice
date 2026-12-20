using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;

namespace _3Sum_15
{
    internal class Program
    {

        //Input: nums = [-1,0,1,2,-1,-4]   [-4, -1, -1, 0, 1, 2]   //////////[3, 0, 1, 2, -1, -4]   ---> [3, -4, 1], [0, 1, -1]
        //Output: [[-1,-1,2],[-1,0,1]]

        //Input: nums = [0, 1, 1]
        //Output: []


        //public static IList<IList<int>> ThreeSum(int[] nums)
        //{
        //    List<IList<int>> result = new List<IList<int>>();

        //    /*for (int i = 0; i < nums.Length; i++)
        //    {
        //        li.Add(nums[i]);
        //    }

        //    foreach(var item in nums)
        //    {
        //        Console.WriteLine(item);
        //    }*/

        //    int left = 0, right = nums.Length - 1, sum = 0;
        //    while(left < right)
        //    {
        //        /*if(sum != nums[left] + nums[right])
        //        {*/

        //        if (nums.Contains(sum - (nums[left] + nums[right])))
        //        {
        //            Console.WriteLine($"[{nums[left]}, {nums[right]}, {sum - (nums[left] + nums[right])}]\n\n");

        //            result.Add(new List<int>() { nums[left], nums[right], sum - (nums[left] + nums[right]) });
        //            Console.WriteLine($"{result}\n\n");

        //                right--;
        //        }
        //        else
        //        {
        //            //left++;
        //            right--;
        //        }
        //        left++;
        //    }

        //    return result;//.Distinct();  //new HashSet<List<int>>(result as IList<IList<int>>); //.ToHashSet();
        //    //return new IList<IList<int>>() { {nums[left], nums[right], sum - nums[left] + nums[right] } };
        //}

        public static IList<IList<int>> ThreeSum(int[] nums)
        {
            List<IList<int>> result = new List<IList<int>>();
            Array.Sort(nums);

            /*
            int left = 0, zero = 0, sum = 0, right = sum - nums[zero];

            while (left < right)
            {
                if(left > 0 && )
            }
            */

            if (nums.All(x => x == 0))
            {
                //var y = 0;
                //return result = { y, y, y};
                //Console.WriteLine("[0, 0, 0]");
                List<int> item = new List<int>() { 0, 0, 0 };
                result.Add(item);
                return result;
            }

            if ((!nums.All(x => x == 0) && nums.All((x) => x >= 0)) || (!nums.All(x => x == 0) && nums.All((x) => x <= 0)))
            {
                Console.WriteLine($"[]");
                return new List<IList<int>>() { };
            }

            if (nums.Length == 3 && nums[0] + nums[1] + nums[2] == 0)
            {
                //Console.WriteLine($"[ {nums[i]}, {nums[i + 1]}, {nums[i + 2]} ]");
                result.Add(new List<int>() { nums[0], nums[1], nums[2] });
                return result;
            }

            int sum = 0;
            for (int i = 0; i < nums.Length - 1; i++)   ////zero = 0; i < (sum - nums[zero]);
            {
                //if (nums[i+1] == 0 && -nums[i] == nums[i+2])
                //{
                //    //Console.WriteLine($"[ {nums[i]}, {nums[i + 1]}, {nums[i + 2]} ]");
                //    result.Add(new List<int>() { nums[i], nums[i + 1], nums[i + 2] });
                //    Console.WriteLine(result);
                //    break;
                //}

                if ((i > 0 && nums[i] == nums[i - 1]))  ////for not having duplicates
                    continue;

                int left = i, right = nums.Length - 1;  //right = nums[0] - nums[0];
                while (left < right)
                {
                    //

                    //if (nums[i] + nums[i + 1] == 0)
                    //    continue;

                    //if (nums.Contains(sum - (nums[i] + nums[i + 1])))
                    //{
                    //    Console.WriteLine($"[ {nums[i]}, {nums[i + 1]}, {sum - (nums[i] + nums[i + 1])} ]");
                    //    result.Add(new List<int>() { nums[i], nums[i + 1], sum - (nums[i] + nums[i + 1]) });
                    //}

                    if (nums.Contains(sum - (nums[left] + nums[right])))
                    {
                        Console.WriteLine($"[ {nums[left]}, {nums[right]}, {sum - (nums[left] + nums[right])} ]");
                        result.Add(new List<int>() { nums[left], nums[right], sum - (nums[left] + nums[right]) });

                        
                    }

                    foreach(var item in result)
                    {
                        if(item.Contains(nums[right]))
                            right--;
                        else 
                            break;
                    }

                    do
                    {
                        right--;
                    } while (right > 0 && nums[right] == nums[right - 1]);


                    //if (nums[right] == nums[right - 1])
                    //    right--;
                }


            }

            return result;
        }

        static void Main(string[] args)
        {
            //int[] nums = { 0, 0, 0, 0 };
            //int[] nums = {-2, 0, 1, 1, 2}; //{-2, 0, 2};
            //int[] nums = { -1, 0, 1, 0 }; //{ -1, 0, 1, 2, -1, -6 }; //-4, -1, -1, 0, 1, 2
            //int[] nums = { -1, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };//{ };  //{ 0, 1, 1 };//{-5, -4, -3, -2, -1};//{-1, -1};//{1, 2, 3, 4, 5};//{ -1, -1, -1, 2, 2 };     //{ 0, 0 , 0}; //
            int[] nums = { -4, -2, -1, 0, 0, 0, 1, 1, 2, 2, 3, 4 };

            Console.WriteLine($"{ThreeSum(nums)}");

            Console.ReadLine();
        }
    }
}




//Input
//nums =
//[-4, -2, -1, 0, 0, 0, 1, 1, 2, 2, 3, 4]
//Output
//[[-2,-1,3],[-1,0,1],[1, 1, -2],[2, 2, -4]]
//Expected
//[[-4, 0, 4], [-4, 1, 3], [-4, 2, 2], [-2, -1, 3], [-2, 0, 2], [-2, 1, 1], [-1, 0, 1], [0, 0, 0]]