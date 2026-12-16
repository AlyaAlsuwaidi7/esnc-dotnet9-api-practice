code = str(input())

finalized = code.replace(" ", "").upper()
amount = len(finalized)
print("Characters:", str(amount))
print("Code:", finalized)

#remove space .replace(" ", "")
#letters all capital .upper()
#counts how many characters .len()

#letters all small .lower()