//*****************************************************************************
//** 2353. Design a Food Rating System                              leetcode **
//*****************************************************************************
//** Foods and nations, ratings rise,                                        **
//** A change can shift the highest prize.                                   **
//** Keep names in order, ties held tight,                                   **
//** The winner shines with every bite.                                      **
//*****************************************************************************

#define HASH_SIZE 40009

typedef struct Food {
    char* name;
    char* cuisine;
    int rating;
} Food;

typedef struct HeapNode {
    Food* food;
    int rating; 
} HeapNode;

typedef struct Heap {
    HeapNode* data; 
    int size;
    int capacity;
} Heap;

typedef struct HashNode {
    char* key;
    void* value;
    struct HashNode* next;
} HashNode;

typedef struct {
    HashNode** foodMap;   
    HashNode** cuisineMap;
} FoodRatings;

static unsigned long hashFunc(const char* s) {
    unsigned long h = 5381;
    int c;
    while ((c = *s++)) h = ((h << 5) + h) + c;
    return h % HASH_SIZE;
}

static void hashInsert(HashNode** table, const char* key, void* value) {
    unsigned long h = hashFunc(key);
    HashNode* node = table[h];
    while (node) {
        if (strcmp(node->key, key) == 0) {
            node->value = value;
            return;
        }
        node = node->next;
    }
    node = (HashNode*)malloc(sizeof(HashNode));
    node->key = strdup(key);
    node->value = value;
    node->next = table[h];
    table[h] = node;
}

static void* hashGet(HashNode** table, const char* key) {
    unsigned long h = hashFunc(key);
    HashNode* node = table[h];
    while (node) {
        if (strcmp(node->key, key) == 0) return node->value;
        node = node->next;
    }
    return NULL;
}

static Heap* heapCreate(int capacity) {
    Heap* h = (Heap*)malloc(sizeof(Heap));
    h->capacity = capacity > 1 ? capacity : 16;
    h->data = (HeapNode*)malloc(sizeof(HeapNode) * (h->capacity + 1));
    h->size = 0;
    return h;
}

static int heapNodeGreater(const HeapNode* a, const HeapNode* b) {
    if (a->rating != b->rating) return a->rating > b->rating;
    return strcmp(a->food->name, b->food->name) < 0;
}

static void heapSwapNode(HeapNode* a, HeapNode* b) {
    HeapNode tmp = *a;
    *a = *b;
    *b = tmp;
}

static void heapPush(Heap* h, Food* f) {
    if (h->size + 1 >= h->capacity) {
        int newcap = h->capacity * 2;
        HeapNode* nd = (HeapNode*)realloc(h->data, sizeof(HeapNode) * (newcap + 1));
        if (nd) {
            h->data = nd;
            h->capacity = newcap;
        }
    }
    h->size += 1;
    int i = h->size;
    h->data[i].food = f;
    h->data[i].rating = f->rating;

    while (i > 1) {
        int p = i / 2;
        if (heapNodeGreater(&h->data[i], &h->data[p])) {
            heapSwapNode(&h->data[i], &h->data[p]);
            i = p;
        } else break;
    }
}

static void heapPop(Heap* h) {
    if (h->size == 0) return;
    h->data[1] = h->data[h->size];
    h->size -= 1;
    int i = 1;
    while (1) {
        int l = i * 2, r = l + 1, best = i;
        if (l <= h->size && heapNodeGreater(&h->data[l], &h->data[best])) best = l;
        if (r <= h->size && heapNodeGreater(&h->data[r], &h->data[best])) best = r;
        if (best == i) break;
        heapSwapNode(&h->data[i], &h->data[best]);
        i = best;
    }
}

FoodRatings* foodRatingsCreate(char** foods, int foodsSize, char** cuisines, int cuisinesSize, int* ratings, int ratingsSize) {
    FoodRatings* obj = (FoodRatings*)malloc(sizeof(FoodRatings));
    obj->foodMap = (HashNode**)calloc(HASH_SIZE, sizeof(HashNode*));
    obj->cuisineMap = (HashNode**)calloc(HASH_SIZE, sizeof(HashNode*));

    for (int i = 0; i < foodsSize; ++i) {
        Food* f = (Food*)malloc(sizeof(Food));
        f->name = strdup(foods[i]);
        f->cuisine = strdup(cuisines[i]);
        f->rating = ratings[i];

        hashInsert(obj->foodMap, f->name, f);

        Heap* h = (Heap*)hashGet(obj->cuisineMap, f->cuisine);
        if (!h) {
            h = heapCreate(16);
            hashInsert(obj->cuisineMap, f->cuisine, h);
        }
        heapPush(h, f);
    }
    return obj;
}

void foodRatingsChangeRating(FoodRatings* obj, char* food, int newRating) {
    Food* f = (Food*)hashGet(obj->foodMap, food);
    if (!f) return;
    f->rating = newRating;
    Heap* h = (Heap*)hashGet(obj->cuisineMap, f->cuisine);
    if (!h) return;
    heapPush(h, f);
}

char* foodRatingsHighestRated(FoodRatings* obj, char* cuisine) {
    Heap* h = (Heap*)hashGet(obj->cuisineMap, cuisine);
    if (!h) return NULL;
    while (h->size > 0) {
        HeapNode* top = &h->data[1];
        Food* f = top->food;
        if (top->rating != f->rating) {
            heapPop(h);
            continue;
        }
        return f->name;
    }
    return NULL;
}

static void freeFoodMap(HashNode** table) {
    for (int i = 0; i < HASH_SIZE; ++i) {
        HashNode* node = table[i];
        while (node) {
            HashNode* nxt = node->next;
            Food* f = (Food*)node->value;
            if (f) {
                if (f->name) free(f->name);
                if (f->cuisine) free(f->cuisine);
                free(f);
            }
            if (node->key) free(node->key);
            free(node);
            node = nxt;
        }
    }
    free(table);
}

static void freeCuisineMap(HashNode** table) {
    for (int i = 0; i < HASH_SIZE; ++i) {
        HashNode* node = table[i];
        while (node) {
            HashNode* nxt = node->next;
            Heap* h = (Heap*)node->value;
            if (h) {
                if (h->data) free(h->data);
                free(h);
            }
            if (node->key) free(node->key);
            free(node);
            node = nxt;
        }
    }
    free(table);
}

void foodRatingsFree(FoodRatings* obj) {
    if (!obj) return;
    freeFoodMap(obj->foodMap);
    freeCuisineMap(obj->cuisineMap);
    free(obj);
}

/**
 * Your FoodRatings struct will be instantiated and called as such:
 * FoodRatings* obj = foodRatingsCreate(foods, foodsSize, cuisines, cuisinesSize, ratings, ratingsSize);
 * foodRatingsChangeRating(obj, food, newRating);
 
 * char* param_2 = foodRatingsHighestRated(obj, cuisine);
 
 * foodRatingsFree(obj);
*/