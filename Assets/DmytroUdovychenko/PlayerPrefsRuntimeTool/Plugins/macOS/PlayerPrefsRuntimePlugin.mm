// PlayerPrefsRuntimePlugin.mm macOS
// ====================================================
// PlayerPrefsRuntime Tool - Unity Plugin
// Author: Dmytro Udovychenko
// Contact: https://www.linkedin.com/in/dmytro-udovychenko/
// License: MIT
// © 2025 Dmytro Udovychenko. All rights reserved.
// ====================================================
#import <Foundation/Foundation.h>
#include <math.h>
#include <stdint.h>
#include <stdlib.h>
#include <string.h>

// A partial snapshot may be displayed, but must never authorize deletion.
// NULL signals failure. Successful buffers are owned by the caller.
#include <math.h>
#include <stdint.h>
#include <stdlib.h>
#include <string.h>

// A partial snapshot may be displayed, but must never authorize deletion.
// NULL signals failure. Successful buffers are owned by the caller.
extern "C" char* GetPlayerPrefsJSONWithStatus(int *complete)
{
    if (complete) *complete = 0;
    @autoreleasepool {
        @try {
            NSString *bundleId = [[NSBundle mainBundle] bundleIdentifier];
            if (bundleId.length == 0) return NULL;
            // The on-disk plist can lag behind a successful PlayerPrefs.Save().
            NSDictionary *source = [[NSUserDefaults standardUserDefaults] persistentDomainForName:bundleId];
            if (!source) return NULL;

            NSMutableDictionary *prefs = [NSMutableDictionary dictionary];
            if (!prefs) return NULL;
            for (id key in source) {
                id value = source[key];
                if (![key isKindOfClass:[NSString class]]) continue;
                if ([value isKindOfClass:[NSString class]] ||
                    ([value isKindOfClass:[NSNumber class]] && isfinite([value doubleValue]))) {
                    prefs[key] = value;
                }
            }

            if (![NSJSONSerialization isValidJSONObject:prefs]) return NULL;
            NSData *data = [NSJSONSerialization dataWithJSONObject:prefs options:0 error:NULL];
            size_t length = data.length;
            const void *bytes = data.bytes;
            if (!bytes || !length || length == SIZE_MAX) return NULL;

            int allIncluded = (prefs.count == source.count);
            char *buffer = (char*)malloc(length + 1);
            if (!buffer) {
                NSLog(@"[PlayerPrefsRuntime] Insufficient memory for native preferences");
                return NULL;
            }
            memcpy(buffer, bytes, length);
            buffer[length] = '\0';
            if (complete) *complete = allIncluded;
            return buffer;
        }
        @catch (NSException *exception) {
            // Keep system exception details and preference contents out of logs.
            return NULL;
        }
    }
}

extern "C" char* GetPlayerPrefsJSON()
{
    return GetPlayerPrefsJSONWithStatus(NULL);
}

extern "C" void FreeMemory(char* ptr)
{
    free(ptr);
}
