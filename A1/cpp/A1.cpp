#include <algorithm>
#include <string>
#include <vector>

using std::string;
using std::vector;

namespace A1 {

template <typename T>
T MaximumValue(T value) {
    return value;
}

template <typename T, typename... Args>
T MaximumValue(T first, Args... rest) {
    T sub = MaximumValue(rest...);
    return first > sub ? first : sub;
}

vector<int> CommonIntegerElements(const int a[], const int b[], int lenA, int lenB) {
    vector<int> result;
    for (int i = 0; i < lenA; i++) {
        for (int j = 0; j < lenB; j++) {
            if (a[i] == b[j]) {
                if (std::find(result.begin(), result.end(), a[i]) == result.end()) {
                    result.push_back(a[i]);
                }
                break;
            }
        }
    }
    std::sort(result.begin(), result.end());
    return result;
}

vector<string> CommonStringElements(const string a[], const string b[], int lenA, int lenB) {
    vector<string> result;
    for (int i = 0; i < lenA; i++) {
        for (int j = 0; j < lenB; j++) {
            if (a[i] == b[j]) {
                if (std::find(result.begin(), result.end(), a[i]) == result.end()) {
                    result.push_back(a[i]);
                }
                break;
            }
        }
    }
    std::sort(result.begin(), result.end());
    return result;
}

template <typename T>
vector<T> CommonElements(const T a[], const T b[], int lenA, int lenB) {
    vector<T> result;
    for (int i = 0; i < lenA; i++) {
        for (int j = 0; j < lenB; j++) {
            if (a[i] == b[j]) {
                if (std::find(result.begin(), result.end(), a[i]) == result.end()) {
                    result.push_back(a[i]);
                }
                break;
            }
        }
    }
    return result;
}

}  // namespace A1
