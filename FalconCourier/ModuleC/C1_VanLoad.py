parcels = int(input())
capacity = int(input())

# // division returns whole numbers always
# % gives remainder

vans = parcels // capacity
if parcels % capacity != 0:
    vans = vans + 1

remaining = parcels % capacity

if remaining == 0:
    remaining == capacity
#python cannot add string and int in the same sentence to please convert
print("Vans needed: ", str(vans))
print("Parcels in the last van: ", str(remaining))