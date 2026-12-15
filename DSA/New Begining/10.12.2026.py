#  Count digits
# class Solution:
#     def Solve(num):
#         count=0
#         while (num>0):
#             count+=1
#             num//=10
#         return count
# n=int(input())
# print(Solution.Solve(n))

# Palindrome

class Solution:
    def Solve(num):
        revnum=0
        while num>0:
            digit=num%10
            revnum=revnum*10+digit
            num//=10
        return revnum
n=int(input())
print(Solution.Solve(n)==n)