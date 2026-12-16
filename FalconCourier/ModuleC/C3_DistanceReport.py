numbers = input().split()

for i in range(len(numbers)):
    numbers[i] = int(numbers[i])

total = len(numbers)
moreThan5 = 0
biggest = numbers[0]

for i in range(len(numbers)):
    if numbers[i] > 5:
        moreThan5 = moreThan5 + 1

    if numbers[i] > biggest:
        biggest = numbers[i]

print("Deliveries checked:", total)
print("Long trips:", moreThan5)
print("Longest Trip:", biggest, "km")