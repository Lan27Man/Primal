// Copyright (c) Arash Khatami
// Distributed under the MIT License. See the LICENSE file in the project root for more information.

#pragma once

#pragma warning(disable: 4530) // Disable exception warning

// C/C++
#include <stdint.h>
#include <assert.h>
#include <typeinfo>
#include <memory>
#include <unordered_map>
#include <string>

#if defined(_WIN64)
#include <DirectXMath.h>
#endif

// Common headers
#include "PrimitiveTypes.h"

#include "../Utilities/Utilities.h"
#include "../Utilities/MathTypes.h"
