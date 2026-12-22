def MaximumValue(*args):
    if not args:
        raise ValueError("At least one value is required")
    best = args[0]
    for val in args[1:]:
        if val > best:
            best = val
    return best


def CommonIntegerElements(nums1, nums2):
    set2 = set(nums2)
    return sorted({x for x in nums1 if x in set2})


def CommonStringElements(str1, str2):
    set2 = set(str2)
    return sorted({s for s in str1 if s in set2})


def CommonElements(seq1, seq2):
    set2 = set(seq2)
    seen = set()
    result = []
    for item in seq1:
        if item in set2 and item not in seen:
            seen.add(item)
            result.append(item)
    return result
