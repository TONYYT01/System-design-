# class Solution:
#     def Mysolution(nums):
#         largest=float("-inf")
#         seclar=float("-inf")

#         for i in range(len(nums)):
#             if nums[i]>largest:
#                 seclar=largest
#                 largest=nums[i]
#             elif nums[i]<largest and nums[i]>seclar:
#                 seclar=nums[i]
#         if seclar==float("-inf"):
#             return -1
#         return seclar
# print(Solution.Mysolution([9,8,8,2,1,1]))

