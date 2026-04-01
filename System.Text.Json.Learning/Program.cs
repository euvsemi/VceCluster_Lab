using System.Text.Json.Nodes;

namespace System.Text.Json.Learning
{
    internal class Program
    {
        private static void Main(string[] args)
        {

            {
                var options = new JsonReaderOptions
                {
                    AllowTrailingCommas = true,
                    CommentHandling = JsonCommentHandling.Skip
                };

                string json = """
                                        {
                      "files": [
                        {
                          "fileName": "./AccentedCommandLineParser.dll",
                          "SPDXID": "SPDXRef-File--AccentedCommandLineParser.dll-4238E9697D7D977970BD588E1B48F654E2B8C8B1",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "67b4f436cd27002d8e846bc409c57f3077e2e96fa06ce1d9d35b402789a88a7d"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "4238e9697d7d977970bd588e1b48f654e2b8c8b1"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-file-l1-2-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-file-l1-2-0.dll-3C9909332E94F7B7386664A90F52730F4027A75A",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "03bd3217eae0ef68521b39556e7491292db540f615da873dd8da538693b81862"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3c9909332e94f7b7386664a90f52730f4027a75a"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-namedpipe-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-namedpipe-l1-1-0.dll-EFD8445656A0688E5A8F20243C2419984BB7743E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "0bfedb0d28e41e70bf9e4da11e83f3a94c2191b5cd5dd45d9e9d439673b830ce"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "efd8445656a0688e5a8f20243c2419984bb7743e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-synch-l1-2-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-synch-l1-2-0.dll-15688BF3C9330309EC5EA602C0AD5AF1FD68BC30",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9dfd114e4182662a669a3b9054dd2a24d96dd66ed96a8b2ac05601928b2084d5"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "15688bf3c9330309ec5ea602c0ad5af1fd68bc30"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-crt-heap-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-crt-heap-l1-1-0.dll-B46152E70D5D3D75D61D4CCDB50403BD08BB9354",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "6c0e0d22b65329f4948fcf36c8048a54ccccbf6c05b330b2c1a686f3e686eed0"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b46152e70d5d3d75d61d4ccdb50403bd08bb9354"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-crt-string-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-crt-string-l1-1-0.dll-DB2D37F3C04A2C2D4B6F9B3FD82C1BE091E85D2C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "44ddab31c182235ac5405d31c1cba048316cc230698e392a732ac941ec683bad"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "db2d37f3c04a2c2d4b6f9b3fd82c1be091e85d2c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Azure.Storage.Blobs.dll",
                          "SPDXID": "SPDXRef-File--Azure.Storage.Blobs.dll-37149FA992D8D0634725EE96FB69836B11B20131",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "904af67b21e44572794790c0888acef658724a51fbd425cca4c052467a045b35"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "37149fa992d8d0634725ee96fb69836b11b20131"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./DotNetZip.dll",
                          "SPDXID": "SPDXRef-File--DotNetZip.dll-43456419D456F797C858676F851D917B6B831CD6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "bac130778b1a65cf25d68de4da161478172e7688ff130b7775eada7a873a0f87"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "43456419d456f797c858676f851d917b6b831cd6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./func.pdb",
                          "SPDXID": "SPDXRef-File--func.pdb-E0AA7D8A09E4E771BEFCB044267AC1AD1B68135D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "caed546941ec7c332573fa68286967f89cec47c8b8c2955fddb76bb2de37e857"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e0aa7d8a09e4e771befcb044267ac1ad1b68135d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Grpc.Net.ClientFactory.dll",
                          "SPDXID": "SPDXRef-File--Grpc.Net.ClientFactory.dll-8B5D554B6975CA5616691D24BE9B39F8D03836C7",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "656943e089ff9beaba075a16d2d67c3ecaf1a5b9a0ac27a167205fd061cddb69"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8b5d554b6975ca5616691d24be9b39f8d03836c7"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AI.PerfCounterCollector.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AI.PerfCounterCollector.dll-D4C5FD15918DD4792642B45B3F76F49D83A25967",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "283080d6b401cb40f88e54224632de27bbedd381b64fe6a0e52e152d0a84364f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d4c5fd15918dd4792642b45b3f76f49d83a25967"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Authentication.Cookies.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Authentication.Cookies.dll-F78C48E5D0B1BCD4CFD9CA9FE67D2912E4290CB7",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f9a84502d15eae1c647600b99cbdc570aa6bb46f98cec909e535177f795b661d"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "f78c48e5d0b1bcd4cfd9ca9fe67d2912e4290cb7"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Components.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Components.dll-A151424A4096FD1066143F8F94D8327718EB620F",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "6cfe7ce8141aaa555d9c47a463ca04a4e6623becb5f249152bea2cb638e86506"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a151424a4096fd1066143f8f94d8327718eb620f"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Cryptography.KeyDerivation.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Cryptography.KeyDerivation.dll-1295F1C21D02FC3D5B9682C1F6D0FD87E2A0138E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "2ac477d99448d81ffef8f561de2454e5277ec1fbb80dc356afc4297ba5e35c5c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "1295f1c21d02fc3d5b9682c1f6d0fd87e2a0138e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.HostFiltering.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.HostFiltering.dll-9C6946429432375E28747F1E9EB01904BE5C2D75",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9ab04e5ca31882643b48d9f71eef863a35bb0ededc64be261b1c946303ed6f73"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "9c6946429432375e28747f1e9eb01904be5c2d75"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Http.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Http.dll-3BF471616AE58FD5F993ACED5499D8804DEAEC25",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "69337e0810a657588c415b459f39d117e0761c1ff5cc164f4a31a95b19dcd07b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3bf471616ae58fd5f993aced5499d8804deaec25"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.JsonPatch.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.JsonPatch.dll-C5B81C5E5F50B272BAB343D7D7D343796E651D86",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e6263a89a8864168b1a7a1496bdccf4f52aa5f9ac0423e0bbb910fd1517bc313"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c5b81c5e5f50b272bab343d7d7d343796e651d86"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Mvc.DataAnnotations.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Mvc.DataAnnotations.dll-31A8BBB7D0687EBF997F8E80A3AE7ACCD5EB2593",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "554f59e55f6138ab7b07d08220399de5d90ddb6e31ad0bed9e0514f14142f508"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "31a8bbb7d0687ebf997f8e80a3ae7accd5eb2593"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Mvc.RazorPages.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Mvc.RazorPages.dll-01F4AD5341CCB9B71F6DB33CDB3B489FFF46E6C4",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "82b44ece3aaf240b1c1efd717a455c869367d97a6460d2079d327569a8e80872"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "01f4ad5341ccb9b71f6db33cdb3b489fff46e6c4"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.ResponseCaching.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.ResponseCaching.dll-7B7E2AD4BC2EB6ADDDA1DDA923DDEE6548DFEF89",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "99caa6ff1f44e60fc4854155ed92a8104226fc6fc152a7a5d8fb9f41bd9aca45"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "7b7e2ad4bc2eb6addda1dda923ddee6548dfef89"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Server.Kestrel.Core.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Server.Kestrel.Core.dll-83ECD106FCB581E718E2BD80071748E72ACB4CFC",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1473736686bbdafe9b96e04c816d0f1e2242c10e952aacb6a4ec6188c996e795"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "83ecd106fcb581e718e2bd80071748e72acb4cfc"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.SignalR.Protocols.Json.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.SignalR.Protocols.Json.dll-D136FC975E6D97DA3D5ED1E86C977C8A64CED8A9",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9aa7b29a6560403e0e52cdabe5d67f79ab942919c6e5535f16fc4554769299cc"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d136fc975e6d97da3d5ed1e86c977c8a64ced8a9"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.AppService.Proxy.Client.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.AppService.Proxy.Client.dll-7BF3ABCF75F36F79CC12D9C09F0F823679ABEBD6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "054df8aa228e897a41df3b644d50f914d87fb5ed3f44e70afe7606ce42913dda"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "7bf3abcf75f36f79cc12d9c09f0f823679abebd6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.WebJobs.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.WebJobs.dll-5809F0EBE1A6CB25D22A64240BA7FAEA04A62FDC",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1de30d6eeca44fa6e5d513c61e512e060ab0e02e04b776d48a4c66a888059d02"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "5809f0ebe1a6cb25d22a64240ba7faea04a62fdc"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.WebJobs.Script.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.WebJobs.Script.Abstractions.dll-074B816E603278ACBBA2C990F2AF766EB967BF7D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "bbbd2a8d52c9f975cf7052112b401481f863aaf93907aa504eeacabb377ff4f2"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "074b816e603278acbba2c990f2af766eb967bf7d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.CodeAnalysis.CSharp.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.CodeAnalysis.CSharp.dll-C5B2C78D21FFB125732DD6645650A3F0279F85E1",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d0144eb8f2bf7a73350590ab6e46c549960bb0c791cb186be49b5a4ed290adc3"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c5b2c78d21ffb125732dd6645650a3f0279f85e1"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Azure.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Azure.dll-18A131ABA7C14A1BA4FE149F86B85D78AE66AAA9",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "83a736bf59f839bd94d1ea029103c4b9e548a3a3bf4c83d7a3d384db451bb246"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "18a131aba7c14a1ba4fe149f86b85d78ae66aaa9"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Configuration.FileExtensions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Configuration.FileExtensions.dll-2EC58248244ED63B216614AAF0F46721303D6823",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "20315b572dacce9eedf43858666567a11846aaf2b3923b0b2c89f98fc2d64677"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "2ec58248244ed63b216614aaf0f46721303d6823"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.DependencyModel.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.DependencyModel.dll-5B29874EEF83AA081C896AF8CD685152402D1BA7",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "5d6a726c752967cc15a6184847d7c6ea1991816d99c958574fa3dfbce23bb6c8"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "5b29874eef83aa081c896af8cd685152402d1ba7"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.FileSystemGlobbing.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.FileSystemGlobbing.dll-1BC450942E56AF6CAC76B0F487168CAE67FBE5BF",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a00dce6e331590eff064c4823a82f86b1e3f5677f35bf94b9d81bb84a3430b30"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "1bc450942e56af6cac76b0f487168cae67fbe5bf"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Logging.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Logging.Abstractions.dll-A847DE1CDB20C6569AE247E2DFF1A7F0E5A609A7",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "117d23f2dc76d701decbaa71f62434f9fe7df10c7bcd0d3f55764b6673f0cff0"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a847de1cdb20c6569ae247e2dff1a7f0e5a609a7"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Logging.TraceSource.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Logging.TraceSource.dll-5DD3E4594D10AECEFF91411BF598D831896B9ED3",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "be32df778ac79b2d35ee9217fa15b521602293d0da863e55c1539cb6502314d0"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "5dd3e4594d10aeceff91411bf598d831896b9ed3"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Identity.Client.Extensions.Msal.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Identity.Client.Extensions.Msal.dll-3BCB3686A3264FEA39DCEF857B4226DB6E1DF2B1",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ca0d5c78bfd636318acc2721be2871fe7d43f6e850cdf29e071532f4c480984b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3bcb3686a3264fea39dcef857b4226db6e1df2b1"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.JSInterop.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.JSInterop.dll-23D4E2156FEAB74DDDCE974A643CFE2EDBDEA40E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "279fd4eab36d1a2356db6817ddbf614ce096b2c4880d292f8eac00a664944e2a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "23d4e2156feab74dddce974a643cfe2edbdea40e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.VisualBasic.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.VisualBasic.dll-E1B3C77FFA565A735BFAFD66A70871A0988ADD6C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a97d06c56fd8c43411a16160e05d421a5c8ec4de746f62890a5b874a0d266052"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e1b3c77ffa565a735bfafd66a70871a0988add6c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./mscordaccore_amd64_amd64_6.0.2623.60508.dll",
                          "SPDXID": "SPDXRef-File--mscordaccore-amd64-amd64-6.0.2623.60508.dll-60659D082531F728C16BC3959011CB744802C6BF",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "7130e7294d76b9abc55d45558bbc233921b7a7c2e156f2453451a3b3c60eee9a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "60659d082531f728c16bc3959011cb744802c6bf"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Newtonsoft.Json.dll",
                          "SPDXID": "SPDXRef-File--Newtonsoft.Json.dll-3DF82EBBA50086DE83AEE27C63255E80F2D73F3B",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "4816c4276f575e4d85b80633a0df2eadf29496fe00bdc33cd7843e61373bde0e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3df82ebba50086de83aee27c63255e80f2d73f3b"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./NuGet.Protocol.dll",
                          "SPDXID": "SPDXRef-File--NuGet.Protocol.dll-A7A4CA6D2215273F2DCA356B8E29F352F791F022",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b0f191434ddc6e7534bc6c789f5369fcae17ec34b1ddd63ed143fd42140ce571"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a7a4ca6d2215273f2dca356b8e29f352f791f022"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Collections.NonGeneric.dll",
                          "SPDXID": "SPDXRef-File--System.Collections.NonGeneric.dll-4CF4918D8AFC36DD1DE931FBF4F3FB977A320131",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "c88efd6dc8b05c0a5eb89c4ab4af052bac83b9572c9c59daf04d1fa1716086e8"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "4cf4918d8afc36dd1de931fbf4f3fb977a320131"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Configuration.ConfigurationManager.dll",
                          "SPDXID": "SPDXRef-File--System.Configuration.ConfigurationManager.dll-2132451E6DC8B1C18568181DDB5D697A491EF7FA",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "4668f89524fcb4d71950e0ad7e0d56e5e5db2c70e395ad49f7db6a8164cc50d6"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "2132451e6dc8b1c18568181ddb5d697a491ef7fa"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Diagnostics.Debug.dll",
                          "SPDXID": "SPDXRef-File--System.Diagnostics.Debug.dll-1C209D0B50CF99E8A16A64FFDBFB06BD4FAD85FD",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "c98f6c590efdb561ddacc2e0efe8b333465c58c53a9e3d3eb568cdee9573566c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "1c209d0b50cf99e8a16a64ffdbfb06bd4fad85fd"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Diagnostics.TextWriterTraceListener.dll",
                          "SPDXID": "SPDXRef-File--System.Diagnostics.TextWriterTraceListener.dll-F73F335B4F59B7D25A224833A0AF54076C05A60E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b9816c436c1d890c62805c83436289bd07b70a6723fd91b2fbe8ab50f2f69f0a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "f73f335b4f59b7d25a224833a0af54076c05a60e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Dynamic.Runtime.dll",
                          "SPDXID": "SPDXRef-File--System.Dynamic.Runtime.dll-E95FBE43ABE48311D5E01472EF3040F925F18809",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1996d1d87c1ba70ebc3171cd527790e96c18237f244c01f0d6d1a50d71dcb0f2"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e95fbe43abe48311d5e01472ef3040f925f18809"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.Compression.dll",
                          "SPDXID": "SPDXRef-File--System.IO.Compression.dll-CCF1D82EF368278AC9F8E14CE924D373B9BE97FD",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "59f32870231eaf00e6b9b9d8cd5fa709d163d3168f76fc1b9c4221f22b5a1854"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ccf1d82ef368278ac9f8e14ce924d373b9be97fd"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.FileSystem.Primitives.dll",
                          "SPDXID": "SPDXRef-File--System.IO.FileSystem.Primitives.dll-C2F4ABD15AF472A7495F885AAD1A25FAB15F9BFF",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "5177a01f7c68f1f10bb029ca99e164335c31741baf4ae77bc423f74404e89d84"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c2f4abd15af472a7495f885aad1a25fab15f9bff"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.UnmanagedMemoryStream.dll",
                          "SPDXID": "SPDXRef-File--System.IO.UnmanagedMemoryStream.dll-A8785D26290801E9F183F420C7E7252D602B4A0C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "64630ef9f099f250edf66532e23b7cd21a9529f4e801e4efb6712d96f654a598"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a8785d26290801e9f183f420c7e7252d602b4a0c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.Http.dll",
                          "SPDXID": "SPDXRef-File--System.Net.Http.dll-520A719987D3A3B3D8FE61772B76DD0C9E67CCBE",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "bd082f7e55632ed3fc7ec4a09d7939ac09494cbd6044bdbaf96f74588bcf3088"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "520a719987d3a3b3d8fe61772b76dd0c9e67ccbe"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.Primitives.dll",
                          "SPDXID": "SPDXRef-File--System.Net.Primitives.dll-7A32A7A53360ABDAA89A86F77F73657F9C58AD78",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "2dde8036b624e427a48779df6f7b7634dc6d94b62b49febc241c3f82c3e177da"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "7a32a7a53360abdaa89a86f77f73657f9c58ad78"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.WebProxy.dll",
                          "SPDXID": "SPDXRef-File--System.Net.WebProxy.dll-9E251150E9639DFE002BE0345A580C040A7A12A7",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "86dca5d8b498ce0de7a69899bb9db16fccd3b3292960988a051432391934be05"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "9e251150e9639dfe002be0345a580c040a7a12a7"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Private.Uri.dll",
                          "SPDXID": "SPDXRef-File--System.Private.Uri.dll-C14DAFBA9F721507814830ADC32379CAB06029D4",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "aaff427307d962e60123d0655a7284db1898a4fecd18de6916eb5b97d39167c1"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c14dafba9f721507814830adc32379cab06029d4"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Reflection.Emit.dll",
                          "SPDXID": "SPDXRef-File--System.Reflection.Emit.dll-377EB50E2BA6553C33F8215B04B2CF147234A7DD",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "3e78d192a151f54a864b614ca6080401e14897dfe6f0bee5351dd9d4a663805e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "377eb50e2ba6553c33f8215b04b2cf147234a7dd"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Resources.ResourceManager.dll",
                          "SPDXID": "SPDXRef-File--System.Resources.ResourceManager.dll-A52329D62D9B47DF1BA71C9B82B3A48B5A7EF704",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "96d4bf24eace5a710475b1feee55b1d5e8a673fbd5f9e3cbad59e47d0f12b575"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a52329d62d9b47df1ba71c9b82b3a48b5a7ef704"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Runtime.InteropServices.RuntimeInformation.dll",
                          "SPDXID": "SPDXRef-File--System.Runtime.InteropServices.RuntimeInformation.dll-60DDC9EC22C76D7B07ACFAA7A3D2EDE507168F42",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "0ec3268bf1ca5b2e001064487082094ad5402d63ec59d0e7e047a4f35b5b4d82"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "60ddc9ec22c76d7b07acfaa7a3d2ede507168f42"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Runtime.Serialization.Xml.dll",
                          "SPDXID": "SPDXRef-File--System.Runtime.Serialization.Xml.dll-E172A00DED7491935E886727EA99434128D2A04D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "0b861b9ab6023609efdbe49364417afa39b05eca8e8e2a051bffca7c80b6f9bc"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e172a00ded7491935e886727ea99434128d2a04d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Security.Cryptography.Pkcs.dll",
                          "SPDXID": "SPDXRef-File--System.Security.Cryptography.Pkcs.dll-8F5DA6A4877C7AF58BC3DA02FBC5AF8C056A115D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "436ea03ed3350eefdad06cd9a0c275c4d9095a46a77fe3a192a9878b46ffd658"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8f5da6a4877c7af58bc3da02fbc5af8c056a115d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Security.Principal.Windows.dll",
                          "SPDXID": "SPDXRef-File--System.Security.Principal.Windows.dll-DC81857EF0D5D5C19463D152AC9D6C8082FDE0D9",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "47ee35446f57f9e1e7c6bd4c24f75690e3bfc568e4ca779707096d90ccee5dd6"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "dc81857ef0d5d5c19463d152ac9d6c8082fde0d9"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Text.Json.dll",
                          "SPDXID": "SPDXRef-File--System.Text.Json.dll-894BD36BEBD581CF7C7DE052345D7F66A8EAADBB",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b37edd068c2a0894796d9cb54dee0e54bfc2c71d4299b633dbbd10bff27b8943"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "894bd36bebd581cf7c7de052345d7f66a8eaadbb"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Threading.Tasks.Parallel.dll",
                          "SPDXID": "SPDXRef-File--System.Threading.Tasks.Parallel.dll-D694BD9133E4AB8865FA151A7A6B62A41F0B29FF",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d714318df2ae19a98e298ccefebc1a1f0e25bfd0941467099a741bf78e1099bd"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d694bd9133e4ab8865fa151a7a6b62a41f0b29ff"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Web.HttpUtility.dll",
                          "SPDXID": "SPDXRef-File--System.Web.HttpUtility.dll-C52988C473D228F9953DF2CC3400AB55F793256E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "c55bcaf5fe26c1813320739d5238a1b69965e8b3b7622a5b396e73aadc5cf1e7"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c52988c473d228f9953df2cc3400ab55f793256e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Xml.XmlDocument.dll",
                          "SPDXID": "SPDXRef-File--System.Xml.XmlDocument.dll-A08C499ABBD7694BA075FD7D2D85EADE993E3031",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "6b152d7f14a17a769b94953760cf44a321171292ce3629c43983ea4c0c6a4216"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a08c499abbd7694ba075fd7d2d85eade993e3031"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./cs/Microsoft.CodeAnalysis.CSharp.resources.dll",
                          "SPDXID": "SPDXRef-File--cs-Microsoft.CodeAnalysis.CSharp.resources.dll-FEFBC8B90AE15D9201FE849CFBBFE784331D72EF",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "04df5d869b4e5a0324b17a83636c8b036361cc270006f46555391d83ec29a7cd"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "fefbc8b90ae15d9201fe849cfbbfe784331d72ef"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-console-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-console-l1-1-0.dll-FD96CF075A956FBC2B74E1ECC3E7958163B58832",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f0f7cb2a9ffccb43400db88d6bf99f2fcc3161de1ac96c48501d4d522c48c2ca"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "fd96cf075a956fbc2b74e1ecc3e7958163b58832"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-file-l2-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-file-l2-1-0.dll-0CDDAC9AC4DB3BF10A11D4B79085EF9CB3FB84A1",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f957a4c261506484b53534a9be8931c02ec1a349b3f431a858f8215cecfec3f7"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "0cddac9ac4db3bf10a11d4b79085ef9cb3fb84a1"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-processenvironment-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-processenvironment-l1-1-0.dll-A26273DD41DB7B63D3A79ACF6F4F3CF0381A8F02",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "25af1bc31c4a3fb9f1036c9aa51cb0ae8899c499b3eef4cf7281515c1ea27b47"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a26273dd41db7b63d3a79acf6f4f3cf0381a8f02"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-sysinfo-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-sysinfo-l1-1-0.dll-B6C2FE32AE5FA1398F7AE6245C405378E32A7897",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "45d4f1e398e4cc73fd1aaad80219d2a9d3205a228167c819eb6787d7b01fc186"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b6c2fe32ae5fa1398f7ae6245c405378e32a7897"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-crt-locale-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-crt-locale-l1-1-0.dll-AECEB7C071CF1BB000758B6CEEBEFEEC91AD22BD",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "c048a3d7ab951dce1d6d3f5f497b50353f640a1787c6c65677a13c55c8e99983"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "aeceb7c071cf1bb000758b6ceebefeec91ad22bd"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-crt-time-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-crt-time-l1-1-0.dll-D06AEC4008D397756EE841F0E7A435D1C05B5F07",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a409e25a9d3c252cc0a5af9df85d3733e946087b06cd1fb2cf1bf640eb0d49ba"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d06aec4008d397756ee841f0e7a435d1c05b5f07"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Azure.Storage.Common.dll",
                          "SPDXID": "SPDXRef-File--Azure.Storage.Common.dll-1F486FAD20C0AC1BB084A3D1152B031BB8EFA666",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b3238589e3891103ec3be64e433160ce0bdded8aa71eedf2cb6b73d838add8ea"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "1f486fad20c0ac1bb084a3d1152b031bb8efa666"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./DurableTask.AzureStorage.Internal.dll",
                          "SPDXID": "SPDXRef-File--DurableTask.AzureStorage.Internal.dll-2B92CFD4DB94231CC6C6795CB4A61F5233F46606",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d293f666429d00f99afe97a1261c924fcdd8d8983df625c63b459fa378f7aa46"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "2b92cfd4db94231cc6c6795cb4a61f5233f46606"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./func.runtimeconfig.json",
                          "SPDXID": "SPDXRef-File--func.runtimeconfig.json-A62F31CBBF4F8A295F6EE9AD18C685C9E4B7E386",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "5c077292e60c8d432be18a77e2c123752e063229428e70905f25658db9242744"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a62f31cbbf4f8a295f6ee9ad18c685c9e4b7e386"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Grpc.Net.Common.dll",
                          "SPDXID": "SPDXRef-File--Grpc.Net.Common.dll-A560E784167B511F568EC32B3EDEBE9CDB952D6B",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "15088827fc2be67183bb41014e6497693dadf1bc08890ae6163da89bf410e234"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a560e784167b511f568ec32b3edebe9cdb952d6b"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AI.ServerTelemetryChannel.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AI.ServerTelemetryChannel.dll-07767D6651A90AE113BCA18166778E617DEFE407",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f65277afbf99ca9a6ffc70f44bd8483ef34b949529723276eaebb8d288f9d79d"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "07767d6651a90ae113bca18166778e617defe407"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Authentication.Core.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Authentication.Core.dll-E548DDE0A27179D4B6824CAE10E40B1751E16331",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "7aaf1b4443dd3d18319fa712d81fa3e636b5c4a75e61a0c9e0664ec14f2ab456"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e548dde0a27179d4b6824cae10e40b1751e16331"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Components.Forms.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Components.Forms.dll-2A936F527274F228A2F13BDAFE0C62F25F20D12F",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "45813fe0c7e9f27079b8c6dc19516e8a2c5c2be28da53b6be0c6763e9d3430a1"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "2a936f527274f228a2f13bdafe0c62f25f20d12f"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.DataProtection.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.DataProtection.Abstractions.dll-F094ED323979884FE783ABC03C2B2E86C2C781D5",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "94fe89fe1b6187be76d57fffbbb0db55b235587fb218f55faf271cc82a9d6603"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "f094ed323979884fe783abc03c2b2e86c2c781d5"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Hosting.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Hosting.Abstractions.dll-953B9B8D9AD672D86885A461FD08645CE99DDAA0",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "363d645d81c4a5d2abb832a7b496fbd9f9ad3ee5783df58f049c9fd9d235e380"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "953b9b8d9ad672d86885a461fd08645ce99ddaa0"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Http.Extensions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Http.Extensions.dll-413AF1F8BBD128CFB5DA9A0C6980CFCC8B7D69C5",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "359f63201d8fee74a3327ddfef68891f9ce9b86944db7321ddbf5fbb5393eac8"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "413af1f8bbd128cfb5da9a0c6980cfcc8b7d69c5"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Localization.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Localization.dll-AB539C25E1328BEB091D5A6D3B4CDDE1070B361F",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "cbe7ba178300bcd643c3feb2c805fdd50e0a73911e20d1953bb98df84d8e7ab2"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ab539c25e1328beb091d5a6d3b4cdde1070b361f"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Mvc.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Mvc.dll-A05F59266AABF52606A71C0C81DADEC512E19E06",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b22db6a4ec19620aaf3b372eb91c074587d89dfc52cab4f690af160672572cf4"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a05f59266aabf52606a71c0c81dadec512e19e06"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Mvc.TagHelpers.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Mvc.TagHelpers.dll-7AB3B975AFCE0C4DE8EEBDA9AA3CD38C205891F5",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d2e7476a2afeee47b26fb1ffb3884df31aa6b62af8d12973e86991e3f0e5e4a2"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "7ab3b975afce0c4de8eebda9aa3cd38c205891f5"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.ResponseCompression.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.ResponseCompression.dll-65CB6A41C687EBD02046C68474E726CBEB21A030",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "4665bfe58351290ee6b203a9eb698c3149df5a1400ede331683807e35ec514d7"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "65cb6a41c687ebd02046c68474e726cbeb21a030"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Server.Kestrel.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Server.Kestrel.dll-765105D581B9927D24CE97A14E5A2A8935601FB7",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "655c957a42a345a5ca30cb1f710b357feebd4114c338f1c7279cd577801ed5ac"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "765105d581b9927d24ce97a14e5a2a8935601fb7"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.StaticFiles.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.StaticFiles.dll-995C199C8356D3E2B003532042185A6C0F974E94",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b2368389c3eb586c373bd7c6e2dd240dc5c9939a38d3caa0088082863204135d"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "995c199c8356d3e2b003532042185a6c0f974e94"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.AppService.Proxy.Common.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.AppService.Proxy.Common.dll-3F891B86FFDF26C2ADCBF15E0BD7D689C683B9E9",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f8bcd02e6785f7f5dbd2d58e6e2a6dc9644fc4e800d35f80bac84e6c5a3fc1ce"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3f891b86ffdf26c2adcbf15e0bd7d689c683b9e9"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.WebJobs.Extensions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.WebJobs.Extensions.dll-2B5C118FC9823DCC82C31F0226052AD82DE4061A",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "c4d501ffbe2ad5148dc0682063b7bb726ffab1fcf657f00a2c1d774b1780520b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "2b5c118fc9823dcc82c31f0226052ad82de4061a"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.WebJobs.Script.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.WebJobs.Script.dll-5F66C86C433C14BD85C4CC2D6CEECC661AA849D2",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b3fd3615f1b43f82f15b2f98ffb3f552b8f23f23de1df223ceaab6cdf85b8d01"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "5f66c86c433c14bd85c4cc2d6ceecc661aa849d2"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.CodeAnalysis.CSharp.Scripting.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.CodeAnalysis.CSharp.Scripting.dll-65E0430CA062ACF57390D637074824DBE99F4C0C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1ae612ab02b6d0babd91d6664ead7702d1ad47f1a0dd918d8a3e4f7080d25585"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "65e0430ca062acf57390d637074824dbe99f4c0c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Caching.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Caching.Abstractions.dll-DD21FF418CB744F971649F03A8282EB8CDF4EBD4",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "82a1ca5f0cd93d47bc2a6050a80aa050d5709d7bf2a8d75c60401d1461608017"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "dd21ff418cb744f971649f03a8282eb8cdf4ebd4"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Configuration.Ini.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Configuration.Ini.dll-70FC415F07E4862E73755B4136345FEC0C372899",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "0d399798fb6cede18cd4563c8f6c3ab7396ca6584460c666a706d6b83c16c88f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "70fc415f07e4862e73755b4136345fec0c372899"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Diagnostics.HealthChecks.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Diagnostics.HealthChecks.Abstractions.dll-D3885249AEC71D28BA2575491061F20055B9C533",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9bd3f61ce45c6de519d44bf08b843f5f202683542af4b0b2c3f604b6b8fb7068"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d3885249aec71d28ba2575491061f20055b9c533"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Hosting.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Hosting.Abstractions.dll-E2317BEA93F352DE35CCB9AEF5319ABC760E1838",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "17ac656ea464e9c5f449caebab7d88141665024c63c6c253a1f96eb46f798d14"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e2317bea93f352de35ccb9aef5319abc760e1838"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Logging.ApplicationInsights.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Logging.ApplicationInsights.dll-BAD93D3C1D57D589AEFAF71A3324FCE3E1B2D10D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "2e535b4a02d36ccec5504dd4658effbc1e765abd2c1b67ab5ffff277053b0b24"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "bad93d3c1d57d589aefaf71a3324fce3e1b2d10d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.ObjectPool.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.ObjectPool.dll-35C2CD372672885752177BE771E16ABB76A119DD",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "969c1e13fe8ad76153e5fe162568791cb3ca495c94d769db5ad49a31aff53a4f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "35c2cd372672885752177be771e16abb76a119dd"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.IdentityModel.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.IdentityModel.Abstractions.dll-1492E7170C5A67FE6E45E84017844998915FB38C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f4694d23f05cc0263abbcb536d132e243bc9c175ae642387fa98652b880a4be0"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "1492e7170c5a67fe6e45e84017844998915fb38c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Net.Http.Headers.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Net.Http.Headers.dll-4D1293C3DA5FE2EAB4B1F061DBB963630089203C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9a99a750fc1015f06ab0447dd98b84b9451dbc50e6ce5d9a7cf04fbce4ccfd7a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "4d1293c3da5fe2eab4b1f061dbb963630089203c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Win32.Primitives.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Win32.Primitives.dll-6BE8D33ABE9A0E4F92E4B51E56603E1B8527B586",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "3af1fda06b84cc6f5e086b4efbcd5fead9527063ac88bb466d7485541568a14b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6be8d33abe9a0e4f92e4b51e56603e1b8527b586"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./mscordbi.dll",
                          "SPDXID": "SPDXRef-File--mscordbi.dll-59228E924AAD08AC03BD3F716F1D8EEDB11555CA",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ad3724fccbd06606329559d63c01ad720f3c2735a601c979934ff64a1501ae2c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "59228e924aad08ac03bd3f716f1d8eedb11555ca"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./NuGet.Common.dll",
                          "SPDXID": "SPDXRef-File--NuGet.Common.dll-67E2C474068D0891358EB74C516E42041E652E3D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e4f72fbd2faf9507a68896d51a33c8752a2f3b37be64b323f10378dc6c96e557"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "67e2c474068d0891358eb74c516e42041e652e3d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./NuGet.Versioning.dll",
                          "SPDXID": "SPDXRef-File--NuGet.Versioning.dll-117D84CD8BBBE58063D2C0C2EAFB92DAE305FCEB",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e99f5dbe565e8d46c95a93f8864073613633b0f6071d7c521c0d28dcb9a04706"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "117d84cd8bbbe58063d2c0c2eafb92dae305fceb"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Collections.Specialized.dll",
                          "SPDXID": "SPDXRef-File--System.Collections.Specialized.dll-D7902759A141841F414BEB4299D4CE710B4F87C6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "dc410ec80e478d135df1ce019948f80a4103e8e1c602bcbab5f178b2b1821e20"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d7902759a141841f414beb4299d4ce710b4f87c6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Configuration.dll",
                          "SPDXID": "SPDXRef-File--System.Configuration.dll-6E2C0C9519AF1FCC746BC21905E40BAC75D6AC29",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "22a052c9f9b1ae3664f1e00a19b4d24100432d51e46e183ed95a4dfd865aedbc"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6e2c0c9519af1fcc746bc21905e40bac75d6ac29"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Diagnostics.DiagnosticSource.dll",
                          "SPDXID": "SPDXRef-File--System.Diagnostics.DiagnosticSource.dll-EFA9F947280EBCB16FBDEC6F216403C5E8ADD986",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "09afa665dfc7862b535afb3d480585b9083a3414e177298afb5667a8a8d93bfa"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "efa9f947280ebcb16fbdec6f216403c5e8add986"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Diagnostics.Tools.dll",
                          "SPDXID": "SPDXRef-File--System.Diagnostics.Tools.dll-A35B8F8EFEC961DE52DC81AC3D634A0B29FA447F",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "4301bfaa3abf6d079d30314bf840d42fe025833fe87eb583244a818297fd35a4"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a35b8f8efec961de52dc81ac3d634a0b29fa447f"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Formats.Asn1.dll",
                          "SPDXID": "SPDXRef-File--System.Formats.Asn1.dll-C98D5595450381EF49ACA5E053579840260C3447",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ceef6da5310629a4c814c8e151fe963783b60b217c139cf50e7e14d7d17f79a7"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c98d5595450381ef49aca5e053579840260c3447"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.Compression.FileSystem.dll",
                          "SPDXID": "SPDXRef-File--System.IO.Compression.FileSystem.dll-4F76873724D0FE4F536AF9B8E9FB0D4FF74C4DDA",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "dc2e6ef9bfa7509a109124e48c06c76331360c0b956f904a08683248df7e7d13"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "4f76873724d0fe4f536af9b8e9fb0d4ff74c4dda"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.FileSystem.Watcher.dll",
                          "SPDXID": "SPDXRef-File--System.IO.FileSystem.Watcher.dll-235DAB0A33131C3166D06DEC4B9EC01F5A139233",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "502ad5f2ac1d8a4525468b72ad2b08a8e44762862ec93147f3beb58f9ccbaf0a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "235dab0a33131c3166d06dec4b9ec01f5a139233"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Linq.dll",
                          "SPDXID": "SPDXRef-File--System.Linq.dll-94A7CA964D0D0D4E6123DDC59896845A6E5E26AB",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "415a6d400f09154ff5f4e8604fcfa09f6657a1730ee0aeef8bffbf1beeaf7b1c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "94a7ca964d0d0d4e6123ddc59896845a6e5e26ab"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.Http.Formatting.dll",
                          "SPDXID": "SPDXRef-File--System.Net.Http.Formatting.dll-12FAA6143BBBCAF2BF817C62E0D16810CD390765",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "77e95f2754194715e5efd032617294cb27bfad6dd0b39bda93bfb9661ba7bab6"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "12faa6143bbbcaf2bf817c62e0d16810cd390765"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.Quic.dll",
                          "SPDXID": "SPDXRef-File--System.Net.Quic.dll-B9A5C2B170A345737ADE09B66705CD172E3F73B6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "072b294ab46ae79661b0d01b54f3b7fc5e43727b86726321c34d70a1adfc53f3"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b9a5c2b170a345737ade09b66705cd172e3f73b6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.WebSockets.Client.dll",
                          "SPDXID": "SPDXRef-File--System.Net.WebSockets.Client.dll-8054FFB505B3C20BE508A36EAF71328547758ADC",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e71ad059a0e5d40be3f0f1c5c2ea77951e0f2b4da1d5b3c908d05fa402e855fc"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8054ffb505b3c20be508a36eaf71328547758adc"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Private.Xml.dll",
                          "SPDXID": "SPDXRef-File--System.Private.Xml.dll-F7C4D453DAAE1041064DE691EEC5D026FE843F12",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "2319f0ba6be449dfcaa36e5fdc36ef703de5565d7b49ba3ab167f8572fcffc6f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "f7c4d453daae1041064de691eec5d026fe843f12"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Reflection.Emit.ILGeneration.dll",
                          "SPDXID": "SPDXRef-File--System.Reflection.Emit.ILGeneration.dll-DD04088F970F45FB20DA3DEC48577964F8391F68",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "5171d2173f7e5656c4ac51a5bfc2b5d82449aa5a02b4afe32e0df5b4e8ef85f2"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "dd04088f970f45fb20da3dec48577964f8391f68"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Resources.Writer.dll",
                          "SPDXID": "SPDXRef-File--System.Resources.Writer.dll-C04BA0522808684B3094437955F3E31EF9A244E5",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d3ce210870f3f62f5c59203a541ab1c434437ee9d069a2f50ad5ca201ade96f4"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c04ba0522808684b3094437955f3e31ef9a244e5"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Runtime.Intrinsics.dll",
                          "SPDXID": "SPDXRef-File--System.Runtime.Intrinsics.dll-DEC33478D7BE099EEA666F64F002B46EDBC20D1D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "0a67d453cca92b0fe4308e80d5a67cecd20f3df0b5394b95a01aa18fe59366c0"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "dec33478d7be099eea666f64f002b46edbc20d1d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Security.AccessControl.dll",
                          "SPDXID": "SPDXRef-File--System.Security.AccessControl.dll-BE718D987010933441CEFCE1B2C6BAE272C02887",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f4f609ffd64cd8b81d7be8c76304732f7fb6aea101ccd2c07b236f28e3132ac5"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "be718d987010933441cefce1b2c6bae272c02887"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Security.Cryptography.Primitives.dll",
                          "SPDXID": "SPDXRef-File--System.Security.Cryptography.Primitives.dll-F1C5CC889220CFF2AB57404F55991842CCB90CAA",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "3cf915d369ba5b713c4871b4024ffac1e3131a6c340da27c711543bca110acd8"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "f1c5cc889220cff2ab57404f55991842ccb90caa"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Security.SecureString.dll",
                          "SPDXID": "SPDXRef-File--System.Security.SecureString.dll-A1E7EFC59EF4D308EEF9B174BE071112D20053CD",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "8dd590130def3c4066c818d4120e5437bcb83d02791301b127b7eb2614d6dbe6"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a1e7efc59ef4d308eef9b174be071112d20053cd"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Text.RegularExpressions.dll",
                          "SPDXID": "SPDXRef-File--System.Text.RegularExpressions.dll-8AECB0B1A9FC7FD3B07E471070771F7C10F0CE61",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f02f8871612319f55b70a2dacfd68a3f93398a74eb224703d8215fa78777da92"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8aecb0b1a9fc7fd3b07e471070771f7c10f0ce61"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Threading.Thread.dll",
                          "SPDXID": "SPDXRef-File--System.Threading.Thread.dll-D26D4FFE1CCC2F46CCDEE5246241FCB6B7351133",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b89ec48da7d186f15a45ef139f03b90e4dfc37dae3ea9ef687990e201e32ae47"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d26d4ffe1ccc2f46ccdee5246241fcb6b7351133"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Windows.dll",
                          "SPDXID": "SPDXRef-File--System.Windows.dll-3BC2B32A93F63BBEE0CB7D0AA040706999233AD8",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a5546aeacf0be38dac160f471877772671d0bc4474299fa35faa56548e2a0931"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3bc2b32a93f63bbee0cb7d0aa040706999233ad8"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Xml.XmlSerializer.dll",
                          "SPDXID": "SPDXRef-File--System.Xml.XmlSerializer.dll-DC9EB8A6639A51CA0FEBE632E17F68A91BBB89D2",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f1283f42389c8af30d52093025da6f47740bf49166e7725c518ad7b1e79a7da9"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "dc9eb8a6639a51ca0febe632e17f68a91bbb89d2"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./cs/Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--cs-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-2BF9FCA23D1FD4891853CB611003CDAF5AA48A39",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "6b94a219e7ed56ce67e81c72657e4d771ea11f40ac94baf5d6ca1fa1348b3204"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "2bf9fca23d1fd4891853cb611003cdaf5aa48a39"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./es/Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--es-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-2D02659BC7F1B77B88F9429F99D0DED8DFF9C2D0",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a7c634b9b8d44f8b0340372602edfc4ae021c0c1e6d33b76028be208797cdb67"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "2d02659bc7f1b77b88f9429f99d0ded8dff9c2d0"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./it/Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--it-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-8372D8CCFA7334B0E2FF9E475C8328855F7858CD",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ac1d1bd50af2c045d0c54ce6c8da893fee0326e5ea3d6d54783030a7cdc612b8"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8372d8ccfa7334b0e2ff9e475c8328855f7858cd"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./ko/Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--ko-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-80855A0C41EAFE4AB7B7369AA03824D5D621F18A",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "45c7c30406eadfe6bb6a5a30d9dad4911ebc192aab9865ea793a0c79e9d9f4cd"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "80855a0c41eafe4ab7b7369aa03824d5d621f18a"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./pt-BR/Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--pt-BR-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-DDB0CFB000675DBCE994F096F5A0B4762BD15ABC",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ebec2b5d98f8bfb3881dea53fe5ec6fc1e7f90cb098d77411f2724ba7ec047e5"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ddb0cfb000675dbce994f096f5a0b4762bd15abc"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./templates/projectTemplates.4.0.2848.nupkg",
                          "SPDXID": "SPDXRef-File--templates-projectTemplates.4.0.2848.nupkg-F076C943823AB20679E1F90C4A930CFADB99ACCE",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "91b80ee63460a8d86fceb2e204f1ae0fab1c2f1bafe41de42efc882eb02e5ecf"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "f076c943823ab20679e1f90c4a930cfadb99acce"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/locators.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib-locators.py-DB3A5315C1986055E2328743D8CB98176BE86E4F",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "73d13870311a709fee29bb84e41a805687285a9eabb2e0464e488d0d0ab7cd5e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "db3a5315c1986055e2328743d8cb98176be86e4f"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/util.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib-util.py-437B5C3F8CA1A79342D9C180CE78D13E81F72279",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "7f68d908fadc2c2b7a2dc9c2d20532f85babeb4b570fcade03b938ac3a47303c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "437b5c3f8ca1a79342d9c180ce78d13e81f72279"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/_backport/sysconfig.cfg",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib--backport-sysconfig.cfg-1FCF8ACDE702E5E4824D95706A33A586F3D28482",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b3064ac6af516397bdaf73d70ab96f40f32cbce7625990531cb11ba92f0b24b5"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "1fcf8acde702e5e4824d95706a33a586f3d28482"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./zh-Hans/Microsoft.CodeAnalysis.CSharp.resources.dll",
                          "SPDXID": "SPDXRef-File--zh-Hans-Microsoft.CodeAnalysis.CSharp.resources.dll-E68D02F5CF0233CDADE495195582AD3988E2CC42",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1f5d062c647cd55786b2fee6f2dd0d73796f0a5c12b0664b428e38cfaa813834"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e68d02f5cf0233cdade495195582ad3988e2cc42"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-console-l1-2-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-console-l1-2-0.dll-0487AA5E7D283A8840F3005D1E24E8C9ED140974",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "4e978ee035b72032d0b7693e09eed6e112dced6965780bc3e6b8e024ea2366ab"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "0487aa5e7d283a8840f3005d1e24e8c9ed140974"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-handle-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-handle-l1-1-0.dll-4F240C6133D491A4979D90AFA46C11608372917F",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "625667ea50b2bd0bae1d6eb3c7e732e9e3a0dea21b2f9eac3a94c71c5e57f537"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "4f240c6133d491a4979d90afa46c11608372917f"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-processthreads-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-processthreads-l1-1-0.dll-2E4436DBE18D943416A388777D05BFE5CB553DE7",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "0d22ce9d987efd6886a8de66a6a678c287d29b15963b4373f73d79dde42c9827"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "2e4436dbe18d943416a388777d05bfe5cb553de7"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-timezone-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-timezone-l1-1-0.dll-C133DC6416B3346FA5B0F449D7CC6F7DBF580432",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1627b921934053f1f7d2a19948aee06fac5db8ee8d4182e6f071718d0681f235"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c133dc6416b3346fa5b0f449d7cc6f7dbf580432"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-crt-math-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-crt-math-l1-1-0.dll-148DDD11A0D366313F75871007057B3F0485AB33",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f7c5d7394643c95fe14c07773a8a206e74a28db125f9b3976f9e1c8c599f2af1"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "148ddd11a0d366313f75871007057b3f0485ab33"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-crt-utility-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-crt-utility-l1-1-0.dll-BE560F8A63C8E36A7B3FA48FF384F99F69A5D4F7",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "cfb2ee4e426bb00b76163c1a66cf8cfef8d7450cbf9bbce3bc9eb2053f51e0e5"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "be560f8a63c8e36a7b3fa48ff384f99f69a5d4f7"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./clretwrc.dll",
                          "SPDXID": "SPDXRef-File--clretwrc.dll-DDEE2031D3FD8AB436F2AD0F4A9C9F6315AB3779",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "dfa56e1d161c6ff3a8b5e0535972c9525c1d42b8a7adbb7b5036a502daa9cf38"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ddee2031d3fd8ab436f2ad0f4a9c9f6315ab3779"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./DurableTask.Core.Internal.dll",
                          "SPDXID": "SPDXRef-File--DurableTask.Core.Internal.dll-27216B280ED3FC938A90616A2D771FF9CFD2D410",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "97456e09e349bf5cdbed565f93c88ca6837389dbd4299f04615c41835e71e6ff"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "27216b280ed3fc938a90616a2d771ff9cfd2d410"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Google.Protobuf.dll",
                          "SPDXID": "SPDXRef-File--Google.Protobuf.dll-313C2E973028AF7C0F01C4AB8C5013C4EC069E08",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a7809ccac21d0150dc936b7c1e38030b6b411a1fd328f8f8eb15155757ea1289"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "313c2e973028af7c0f01c4ab8c5013c4ec069e08"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./hostfxr.dll",
                          "SPDXID": "SPDXRef-File--hostfxr.dll-A853B96DF7876934DFAE45EF8CDB8C007151D2B2",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "728f92ee30a983f0b25abed53c669d81583df0195ebbafc51624bc18a9e29210"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a853b96df7876934dfae45ef8cdb8c007151d2b2"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AI.WindowsServer.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AI.WindowsServer.dll-BC38DAD496B52687993FB766D5620F5DD2563E00",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "cd322fcdeebcddd8ea307e2d79e499ddf0cc745d7a419105d5906c19eaaa533f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "bc38dad496b52687993fb766d5620f5dd2563e00"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Authentication.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Authentication.dll-31769F23AAE8AAD99CC1D7850FD91912D44AC948",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "592c055c388075ee94c34aac7c0472d5e2959bcd8d5cdd7543040946e9cec1bd"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "31769f23aae8aad99cc1d7850fd91912d44ac948"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Components.Server.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Components.Server.dll-007796609E00CD4ADF0DA8C47FC102A7A56F2EB6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e532d7d9f185d1432a680191fb5075aef13ff71446ebd4ff463d725861602de2"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "007796609e00cd4adf0da8c47fc102a7a56f2eb6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.DataProtection.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.DataProtection.dll-96F08D18FBA4654FB3AC35743B8DBC23324C1DAF",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "96b7496a687fe94a7d1cb1be8f8d662ab19da23982cea610838554983b007bd4"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "96f08d18fba4654fb3ac35743b8dbc23324c1daf"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Hosting.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Hosting.dll-6AF7E7B93CE56642A6EBC30F03CF0277237D877B",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "284abc6e9c806decad768e52481acbae3f40a882bcb1f0d4b5289443d213683f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6af7e7b93ce56642a6ebc30f03cf0277237d877b"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Http.Features.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Http.Features.dll-322651DA6CE61B3B289A6C8D28F65D9615FE5AD6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "05e687ac02538ad10633a6df22d8906def24e1d00064e76be71e951bd9a80262"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "322651da6ce61b3b289a6c8d28f65d9615fe5ad6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Localization.Routing.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Localization.Routing.dll-707A5D768C1810457AE43F0F7AD23BD2F660402B",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "11f42846b2c6dbd1ca4493509f89b5f8ec8c2dc4882fd8abad27e167e2641d4b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "707a5d768c1810457ae43f0f7ad23bd2f660402b"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Mvc.Formatters.Json.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Mvc.Formatters.Json.dll-2AB8DF223F5859632B3AA1FB72D0B16C85DCEC79",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "12fa43152bd7507e5d93af8c4a8ef8a73d3b0806a1ccccdf1040e0c510503f60"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "2ab8df223f5859632b3aa1fb72d0b16c85dcec79"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Mvc.ViewFeatures.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Mvc.ViewFeatures.dll-272E600014245F0A4F634AD7E7706F7C734C6DD7",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "246c6e36a6e2fe0bcb21b59e2e5ba69f03e75c9b92711ca9217521e0f1a09fb9"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "272e600014245f0a4f634ad7e7706f7c734c6dd7"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Rewrite.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Rewrite.dll-9C46D0AB205983310CD4FA8E4370BCD7F0383ECF",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b170c9b5ed13254b0d765d500139bdf0cc077a10d4e5709c719f4d8018e66c86"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "9c46d0ab205983310cd4fa8e4370bcd7f0383ecf"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Server.Kestrel.Transport.Quic.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Server.Kestrel.Transport.Quic.dll-83392B49331C3D8CF4369EB138243A7A14CCB71F",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "0ae27fc792621f681307d3e6f9f9dfbfa85dfe590aaad38d869a7616d9d3993b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "83392b49331c3d8cf4369eb138243a7a14ccb71f"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.WebSockets.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.WebSockets.dll-C02CD6572A9E61643EC42BCF259B39FBF207E0B5",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e53a19175405fe896513df599f6fbe78b3fd26366ce01e2b38b85ccacdc6935d"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c02cd6572a9e61643ec42bcf259b39fbf207e0b5"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.AppService.Proxy.Runtime.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.AppService.Proxy.Runtime.dll-53E204827F45A0B010A4E938460CD3B274197EF0",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d6307376f585e04aa70a76e656b8f0e4c2a573c5b90c643504ff3c314d13de90"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "53e204827f45a0b010a4e938460cd3b274197ef0"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.WebJobs.Extensions.Http.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.WebJobs.Extensions.Http.dll-64DB68F82B59337026670DB2293747CB247C5CB5",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e3ac81aa1a83e3bcf36e84d2c84b01ef89560c27e03824b7a8470f5750837e25"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "64db68f82b59337026670db2293747cb247c5cb5"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.WebJobs.Script.Grpc.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.WebJobs.Script.Grpc.dll-AC755B88564A24B93A465B4FEC357682C5041060",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "765083703b946201fd223d5c08728864f851923f4b5726edae09ede26bdf7edf"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ac755b88564a24b93a465b4fec357682c5041060"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.CodeAnalysis.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.CodeAnalysis.dll-33B6319ED1316A64E6AA986D2C3D52AB33510B99",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "7f46392911ce9740de23f4cf4bc4a526d2633eacb6d3dbd90d18048b5c2d1d39"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "33b6319ed1316a64e6aa986d2c3d52ab33510b99"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Caching.Memory.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Caching.Memory.dll-6D30E39A2BCD42AF1C6A097F69AAB22C6007C27B",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "781faf93f2b2bed25e72ff25201d45af6d42bb7ad1c397269412ed855ebc3ca4"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6d30e39a2bcd42af1c6a097f69aab22c6007c27b"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Configuration.Json.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Configuration.Json.dll-FF61175C96DAD663FDB1D4D3B3892FA35445CADF",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ff178fa866675e0f144ebb60a024317684a9c2fbf3897c070e97a29aa95b1692"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ff61175c96dad663fdb1d4d3b3892fa35445cadf"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Diagnostics.HealthChecks.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Diagnostics.HealthChecks.dll-29D5AB8FF9690594DA60A6C206BF6446230F998D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "7c89326b0b9ba5cb68060b75757ba2c24c81c98432d43268ffdec02a31fbba58"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "29d5ab8ff9690594da60a6c206bf6446230f998d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Hosting.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Hosting.dll-01BCEB25E8EF18ABB5BA3D9CEBC4AC17E9B87FBD",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "57a8026fe4f74fe64ffdf0665a22547296414c89609743462ce43300696e9d6b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "01bceb25e8ef18abb5ba3d9cebc4ac17e9b87fbd"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Logging.Configuration.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Logging.Configuration.dll-1F94D71647EF502151950118B0270B5A5806E816",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1bbec3345269e2bd4f3ac32bf0cca3cb609caf4448b5afb35746789387496bec"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "1f94d71647ef502151950118b0270b5a5806e816"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Options.ConfigurationExtensions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Options.ConfigurationExtensions.dll-D5F06972B9D448BF72126601CA5AC4F8AEEC9821",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ba1332dbd61cc9c8194ea9e9d328215f6d83663abe25cc0f5864ef58bb8c3b3e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d5f06972b9d448bf72126601ca5ac4f8aeec9821"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.IdentityModel.JsonWebTokens.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.IdentityModel.JsonWebTokens.dll-BFF77312DE508716D84E1DA0EF1583B4C337B2C4",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "58277455122589b39c20e94f403fca7d3abcf5488bd9d8702ac75d03770f49f8"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "bff77312de508716d84e1da0ef1583b4c337b2c4"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.NET.StringTools.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.NET.StringTools.dll-D315A047371F37C5F5A1A9B02DC56B7A8C80D5F9",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "6b05a88d27506a4177a26b4e756c4766b8e380db831ba77b78c56fc8df7ae532"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d315a047371f37c5f5a1a9b02dc56b7a8c80d5f9"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Win32.Registry.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Win32.Registry.dll-64A571ED86BAE0E9CB8443E570AB7023442D4BFC",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b72f19849bf37a7e6aa3b03f1a35cee4cfde85c290e5ece56677891aea8c6ebd"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "64a571ed86bae0e9cb8443e570ab7023442d4bfc"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./mscorlib.dll",
                          "SPDXID": "SPDXRef-File--mscorlib.dll-AD4924EACB1CA65DB9CA242A83D0319EA77C497B",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "87385de4cb0c58ce6771120d7b4aee7f09ef002f6a6816b329feeee64bb65aab"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ad4924eacb1ca65db9ca242a83d0319ea77c497b"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./NuGet.Configuration.dll",
                          "SPDXID": "SPDXRef-File--NuGet.Configuration.dll-695512C41C765707E078CC3258AEF592038DDDF2",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "23e162be97360f1b78559b66276665ec4653deddb535f833624b673e319778cc"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "695512c41c765707e078cc3258aef592038dddf2"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./protobuf-net.dll",
                          "SPDXID": "SPDXRef-File--protobuf-net.dll-3AE0EA94626C1C05307629FC045896D2062592A4",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "c3f6ada07e8979a5b795b1caaff390bc99a9c25dcbb9b76dd335c921d7dc84a0"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3ae0ea94626c1c05307629fc045896d2062592a4"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.ComponentModel.Annotations.dll",
                          "SPDXID": "SPDXRef-File--System.ComponentModel.Annotations.dll-37D90786D574208BD613A84D2B61370F10413FB0",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d85d351cfed8f72b9c384ac018dd876c00ebdeb3a9661208244a7f8ba06516aa"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "37d90786d574208bd613a84d2b61370f10413fb0"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Console.dll",
                          "SPDXID": "SPDXRef-File--System.Console.dll-8D30B3923C04FA41232FE24CA6A0D5129DE75F19",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "6aa73d4cd2de58c76dbebae1089d1e9b68a8c6d228542730bfe6606243c05f9c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8d30b3923c04fa41232fe24ca6a0d5129de75f19"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Diagnostics.EventLog.dll",
                          "SPDXID": "SPDXRef-File--System.Diagnostics.EventLog.dll-95442C51070B040335F766C78B094BDB42DC1F21",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "92231eebc2e915529b2fd6aada9984f0de4bf6fd40d1a5617adcfddbfee6e0b0"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "95442c51070b040335f766c78b094bdb42dc1f21"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Diagnostics.TraceSource.dll",
                          "SPDXID": "SPDXRef-File--System.Diagnostics.TraceSource.dll-1D51C0DE701C81394A0B4D041ACCBFAAA3D8DA90",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ec0c26108630ab1fcb3b829b3b0a72a211240a73455ef2313a4cd44e80881118"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "1d51c0de701c81394a0b4d041accbfaaa3d8da90"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Globalization.Calendars.dll",
                          "SPDXID": "SPDXRef-File--System.Globalization.Calendars.dll-61A5B89D1E49B0459F027277A3E4764FAC499F82",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "5397a0fd17cb7a1ca0a207fe37629d1b2b0ad219c5db53d3623d4137b44761c5"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "61a5b89d1e49b0459f027277a3e4764fac499f82"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.Compression.Native.dll",
                          "SPDXID": "SPDXRef-File--System.IO.Compression.Native.dll-12AACE9B4F5F7EAE380D4889472BE4FB427D7A15",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "c2ef2ed3a754f85998dc5ada39c85a8cb621f0afa9026341ecc6f12437c8916d"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "12aace9b4f5f7eae380d4889472be4fb427d7a15"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.Hashing.dll",
                          "SPDXID": "SPDXRef-File--System.IO.Hashing.dll-8EDF3A7714ED9971396B87B8F057656F0B2C38F4",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "74642aed472dd2e66e8e5300a251459ad80acb00b9fc66329f81dfc157001bb9"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8edf3a7714ed9971396b87b8f057656f0b2c38f4"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Linq.Expressions.dll",
                          "SPDXID": "SPDXRef-File--System.Linq.Expressions.dll-B2356DDE709EF1B391FC7595CAA544839CD7A2C4",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a6daa8427dd63351f924ba7f7686e72ee7e1236112729c3314fb0958eff46348"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b2356dde709ef1b391fc7595caa544839cd7a2c4"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.Http.Json.dll",
                          "SPDXID": "SPDXRef-File--System.Net.Http.Json.dll-BDC85FBA7670D55AEAD67D40AEBF21466013A7A2",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "28ededab6cbc889ef0564eff6ec012c7e0e00a6c3baa5585d16b9dc6c5731936"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "bdc85fba7670d55aead67d40aebf21466013a7a2"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.Requests.dll",
                          "SPDXID": "SPDXRef-File--System.Net.Requests.dll-69575D561C6EB55849B9DBDEB6AF9FA7FDE58A0D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "bcf10de183fe7929a8da9deaa106fcd60142bef8384053fbcfe1851b073cf3e2"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "69575d561c6eb55849b9dbdeb6af9fa7fde58a0d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.WebSockets.dll",
                          "SPDXID": "SPDXRef-File--System.Net.WebSockets.dll-982935298666FFB732524BC6D25E2FF430E5DCF5",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9d7bf6943a4272b044d167fed8db3d7e0e8abc056169458742f927019aea0fb9"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "982935298666ffb732524bc6d25e2ff430e5dcf5"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Private.Xml.Linq.dll",
                          "SPDXID": "SPDXRef-File--System.Private.Xml.Linq.dll-BD423A211090FC727729F9B492D2777A4755D8E4",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "5321ba44aa3f9c92dd3ab0ad5b2ac98c0523ce3d9c5ff0fda6efe2680e028e95"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "bd423a211090fc727729f9b492d2777a4755d8e4"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Reflection.Emit.Lightweight.dll",
                          "SPDXID": "SPDXRef-File--System.Reflection.Emit.Lightweight.dll-CAE6EFF7289E5A5A05EAD90BADBC563ED6DA05ED",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ea92b3108415bedded1dfd67ff9ef7e5484dae7d5fdcac5cefc251b2b2865c89"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "cae6eff7289e5a5a05ead90badbc563ed6da05ed"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Runtime.CompilerServices.Unsafe.dll",
                          "SPDXID": "SPDXRef-File--System.Runtime.CompilerServices.Unsafe.dll-F90384686C4CBAA79CA09506937AB72BAC746D26",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "76478937536e24cb8fd4a38165680e69972a80c291ab158473241b0798a53257"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "f90384686c4cbaa79ca09506937ab72bac746d26"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Runtime.Loader.dll",
                          "SPDXID": "SPDXRef-File--System.Runtime.Loader.dll-D35844B5A22012FB14E7C92B7D7F402E441C2CB3",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "507d581555df726cf98c7cceac5a9859d82b7a0b369a804f6c2e8c65bce9e154"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d35844b5a22012fb14e7c92b7d7f402e441c2cb3"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Security.Claims.dll",
                          "SPDXID": "SPDXRef-File--System.Security.Claims.dll-9095F6AD9FBA5C7014124D9DEA0CC6DA4917C14E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "2c6fbe65913e5b0542a7dc3c24e14052a8bef19c5bf5919d24ca9d0daecd913f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "9095f6ad9fba5c7014124d9dea0cc6da4917c14e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Security.Cryptography.ProtectedData.dll",
                          "SPDXID": "SPDXRef-File--System.Security.Cryptography.ProtectedData.dll-40DFBC479D15856E1D324BC34D9C83A0FEE5781E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a2c267a61ee145d69128220c10b3ddd451a137273126ef7b4bd306059e1727af"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "40dfbc479d15856e1d324bc34d9c83a0fee5781e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.ServiceModel.Web.dll",
                          "SPDXID": "SPDXRef-File--System.ServiceModel.Web.dll-12E0B9574145A6CD257D09BBE3764EB14629E7DF",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "60a7479798667cd95b61b021673648ae36839ca4eada49db4c28afdf1e83c937"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "12e0b9574145a6cd257d09bbe3764eb14629e7df"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Threading.Channels.dll",
                          "SPDXID": "SPDXRef-File--System.Threading.Channels.dll-7692E1035BF47BCED6CF115270F6F995B1AE1931",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "8ce95ce2f13fc2803c34eaf47d2b1a1c97edd9f708f19120e1814189b2a1220d"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "7692e1035bf47bced6cf115270f6f995b1ae1931"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Threading.ThreadPool.dll",
                          "SPDXID": "SPDXRef-File--System.Threading.ThreadPool.dll-8FCCAB38C0767F68E243DC2B573D6CCB1C1D3085",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1f830b5df9917135cb2c0e4bc5aaa32b94e9c30ccfee13f74292b25006745713"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8fccab38c0767f68e243dc2b573d6ccb1c1d3085"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Windows.Extensions.dll",
                          "SPDXID": "SPDXRef-File--System.Windows.Extensions.dll-B9101BA7E62B0116AC5A7D4064D91F684E25F233",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b0b15ee123d24a220dc3446c96a6273e2fdade71d1f352bf06217bde57778b24"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b9101ba7e62b0116ac5a7d4064d91f684e25f233"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Xml.XPath.dll",
                          "SPDXID": "SPDXRef-File--System.Xml.XPath.dll-FBE6F9D4D334A0950C0130831090F2CE01695C11",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "c3b6ac1271fcdb0114568b90efff773f6b3495c29ecfd42b0eee7db51ab23146"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "fbe6f9d4d334a0950c0130831090f2ce01695c11"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./cs/Microsoft.CodeAnalysis.resources.dll",
                          "SPDXID": "SPDXRef-File--cs-Microsoft.CodeAnalysis.resources.dll-632E7187D3A084E8338B08704BC6A4BECD800310",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "7c68e2bd8181df12d3f72762378dbc131105a401b5524862a59d793fb9d86991"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "632e7187d3a084e8338b08704bc6a4becd800310"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./es/Microsoft.CodeAnalysis.resources.dll",
                          "SPDXID": "SPDXRef-File--es-Microsoft.CodeAnalysis.resources.dll-B89D06036216538FCF8A87686537A758EFB753C1",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "7810e495165436ec60c669696ab088e5a3f69454e19c59cedd118b051868e323"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b89d06036216538fcf8a87686537a758efb753c1"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./it/Microsoft.CodeAnalysis.resources.dll",
                          "SPDXID": "SPDXRef-File--it-Microsoft.CodeAnalysis.resources.dll-6E22826B1E74352DA84AAFA7066B28E675F230C7",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "6b378d578af4ffbaff09e04baa9de5dd33b1494925d6c27af58267db73354986"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6e22826b1e74352da84aafa7066b28e675f230c7"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./ko/Microsoft.CodeAnalysis.resources.dll",
                          "SPDXID": "SPDXRef-File--ko-Microsoft.CodeAnalysis.resources.dll-BE67F0F18CAA52E23BBC12CDF2A9E7D36C9C38C0",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1c772db3646d4ce397135f8cdbf82618833d4eb689bbb674e3f663d15a1ca6fe"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "be67f0f18caa52e23bbc12cdf2a9e7d36c9c38c0"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./pt-BR/Microsoft.CodeAnalysis.resources.dll",
                          "SPDXID": "SPDXRef-File--pt-BR-Microsoft.CodeAnalysis.resources.dll-B4F81EF1C2C3A5DE84E2DE1989AE1E05E2E6ABD6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "34a1b654160bacce1ebb3362c8cb050a6f53071407bb9c020c69d567677a87d2"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b4f81ef1c2c3a5de84e2de1989ae1e05e2e6abd6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./templates/templates.json",
                          "SPDXID": "SPDXRef-File--templates-templates.json-893F5764F0B8E611F14C8370191CF4649A154307",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d1dadde196d4eeb96a9c6bf6846c79bb0ff099016e670a2b395473d6a75aa3ab"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "893f5764f0b8e611f14c8370191cf4649a154307"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/manifest.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib-manifest.py-123BF09D0DC6B63D0EB99667926AD6FEA08CA060",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9d0121626828ade681673c85cf062c5f124046eddfa38124ba7535eb7535ea21"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "123bf09d0dc6b63d0eb99667926ad6fea08ca060"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/version.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib-version.py-A0BCEBA7C302EDDF924024DD88DA9AC891A63F48",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "fe7ec5ea3baf40601c9fbebd13f4876bb7ce71fe44465115ca627f1233d1c06c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a0bceba7c302eddf924024dd88da9ac891a63f48"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/_backport/sysconfig.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib--backport-sysconfig.py-E1A43F2AE60C8C5F4A043DCFC3A7A9CD7B541E01",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "0501c595bea9b9b0a5fddbd3d4d8edcc8b61ca5a1f8ca8aca31db7f6cb438345"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e1a43f2ae60c8c5f4a043dcfc3a7a9cd7b541e01"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./zh-Hans/Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--zh-Hans-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-BB31B9D262407DD476B3982B8BAABFD701BED3E3",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "5d681fd24c9f1463b58de5cb9afe2a6fcf20725ddcc3d814bcca21e45d07e656"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "bb31b9d262407dd476b3982b8baabfd701bed3e3"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-datetime-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-datetime-l1-1-0.dll-400A1F44CD4354DEA0117E79EC04B006D6141B36",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "55e5f10d0dd9c85ff1c6dc7798e46b3a4422fb7ebc583bb00d06a7df2494397b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "400a1f44cd4354dea0117e79ec04b006d6141b36"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-heap-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-heap-l1-1-0.dll-E88F876C9E36D890398630E1B30878AF92DF5B59",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e36b72eafffffb09b3f3a615678a72d561b9469a09f3b4891aba9d809da937a5"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e88f876c9e36d890398630e1b30878af92df5b59"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-processthreads-l1-1-1.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-processthreads-l1-1-1.dll-0B5B08CDF6E749B48254AC811CA09BA95473D47C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a8e2fc077d9a7d2faa85e1e6833047c90b22c6086487b98fc0e6a86b7bf8bf09"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "0b5b08cdf6e749b48254ac811ca09ba95473d47c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-util-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-util-l1-1-0.dll-66CE7A59B82702875D3E7F5B7CF8054D75FF495F",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "2631cadce7f97b9a9e6df4e88f00f5a43ef73b070ee024ed71f0b447a387ff2f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "66ce7a59b82702875d3e7f5b7cf8054d75ff495f"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-crt-multibyte-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-crt-multibyte-l1-1-0.dll-D3349409EC717F942769BA67FECA40557C1423D0",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a38e6786dc8ec6d2717343dbe00bb2fdda008d87935bbd9371ae94e7e004270b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d3349409ec717f942769ba67feca40557c1423d0"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./aspnetcorev2_inprocess.dll",
                          "SPDXID": "SPDXRef-File--aspnetcorev2-inprocess.dll-4A8D4198335E7D79BC0265518DB6A99C33B4EE9E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f8750d2b5a54e4b55a203bffe7b67db1a2491b4a80782c77b0b7ace8d9fd20a7"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "4a8d4198335e7d79bc0265518db6a99c33b4ee9e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./clrjit.dll",
                          "SPDXID": "SPDXRef-File--clrjit.dll-657DA8B47CAA9D49C4A6C89A01DA1F0833ADD5E9",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "aaa2ab0fc6e976e5cb6f0e1908ae97359c297ed5100a923e14e6666d1d037344"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "657da8b47caa9d49c4a6c89a01da1f0833add5e9"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Dynamitey.dll",
                          "SPDXID": "SPDXRef-File--Dynamitey.dll-2EBA0B11C2DBF7A83FA401AF6B5EA0793E48D3A2",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f002539f02fb69cc951fcf897bd702bc83e7e9083419d8878d486226008181a0"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "2eba0b11c2dbf7a83fa401af6b5ea0793e48d3a2"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./gozip.exe",
                          "SPDXID": "SPDXRef-File--gozip.exe-32DFA2D3D08ECE9A766E55D4A11CA2C244A8220C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "761fe0c03ee7e55eb1783297233cd7d038d3ce1c6d8784dc37eb475bcd1d577b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "32dfa2d3d08ece9a766e55d4a11ca2c244a8220c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./hostpolicy.dll",
                          "SPDXID": "SPDXRef-File--hostpolicy.dll-86680EBF9C2CD065F94538B0F0A053D3A6DB14FB",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "22182dfdd29141a69d1d88439661c3218b12f6089d66578448a7583062b3b3bd"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "86680ebf9c2cd065f94538b0f0a053d3a6db14fb"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.ApplicationInsights.AspNetCore.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.ApplicationInsights.AspNetCore.dll-B16BE755C2F4C66E324A75C5B213163C13CCEF31",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b3ee36b8717ef74783062c62111091dbf8466801d5ee95735b8f503b0ea09770"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b16be755c2f4c66e324a75c5b213163c13ccef31"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Authentication.JwtBearer.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Authentication.JwtBearer.dll-A8EE0E7B0CCA26401B1C83E35E37EE1B13CB2F79",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "8b57dc5b609edd2f95f4e82db4b6d06f85ef644eca7f0b97f7acd16b951f07b4"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a8ee0e7b0cca26401b1c83e35e37ee1b13cb2f79"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Components.Web.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Components.Web.dll-2D6EB53C2F204A756087212892348AB831C9325C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "40e4d23cd181ae9a8a23bc6d8e819fb29fd4bfd1278c8dfa93b7cd836ec8f5f7"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "2d6eb53c2f204a756087212892348ab831c9325c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.DataProtection.Extensions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.DataProtection.Extensions.dll-3ED56DDCD799C0E5EE1202C1E2AC592154ED8AC4",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "96521b631ca2f8f14f186df4bf08efbcf590fc383c8c392df62d9dd421208aad"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3ed56ddcd799c0e5ee1202c1e2ac592154ed8ac4"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Hosting.Server.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Hosting.Server.Abstractions.dll-6848E2C2DFA54276E83839D2279AC528B0179C61",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "869c12e516dbf0c6992b1aa384690643d1118d480b1acd97b8343bd07af05fff"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6848e2c2dfa54276e83839d2279ac528b0179c61"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Http.Results.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Http.Results.dll-7A5A634277D535441FE2E66DC3A81EFA96F7E4E4",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "4725257f4a5f1279b94158bd4f579082548a4b0c5e0f9a721b304a8e2d98eb5c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "7a5a634277d535441fe2e66dc3a81efa96f7e4e4"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Metadata.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Metadata.dll-AF1C4C1C85526E337018D6AAFD45AD7825583137",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ae085b4e743e4392bad7ef21fd5d12a2541124e6303ce8b34928a4f242326fc7"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "af1c4c1c85526e337018d6aafd45ad7825583137"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Mvc.Formatters.Xml.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Mvc.Formatters.Xml.dll-1DDAEA19835E9D2A0CA8855430245B90C6DD0137",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b7abdc6f71e49b0131736efd4ed56211c39a47213c1f69c4165eb691799212f2"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "1ddaea19835e9d2a0ca8855430245b90c6dd0137"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Mvc.WebApiCompatShim.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Mvc.WebApiCompatShim.dll-D441290E4FDFE93EC731FF99DE2D3057C103AF83",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f8b8acf0194519cd95a6a29a70e8dc1d1888beb540aa183bd929bfae9867b150"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d441290e4fdfe93ec731ff99de2d3057c103af83"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Routing.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Routing.Abstractions.dll-4D9A7353B89483301AE40BA547C9795048C0807F",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "17643b799c1d7fabbe98b3063820f13bbda7a155abc72df480002589f04c149b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "4d9a7353b89483301ae40ba547c9795048c0807f"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Server.Kestrel.Transport.Sockets.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Server.Kestrel.Transport.Sockets.dll-B4A274FC1DB502CBA0BAD04BD982DE5D0695D527",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "98b36db21f61d963185755ec0b54b782934182f3885af5445d41dbe981e267f2"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b4a274fc1db502cba0bad04bd982de5d0695d527"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.WebUtilities.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.WebUtilities.dll-5369865B42BC327AE4ED3C315925A9ED141193D6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "91c2830d5d884c89a2feb9970725859e79abd04ba60102db099981f438c13da2"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "5369865b42bc327ae4ed3c315925a9ed141193d6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.Cosmos.Table.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.Cosmos.Table.dll-3C079285531FD298D341FF1D14BC2B4B48716866",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "909bbe7ff0ac6678453797ad444643187444122178bb226f2742704bb2950898"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3c079285531fd298d341ff1d14bc2b4b48716866"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.WebJobs.Extensions.Timers.Storage.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.WebJobs.Extensions.Timers.Storage.dll-4F272A52A5997BDC9DA82C6B9689127E72859F73",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "afb51a04181e5d67d2263ed92a830667c2c014aa8202c3f4b99fa2463d73aa3f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "4f272a52a5997bdc9da82c6b9689127e72859f73"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.WebJobs.Script.WebHost.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.WebJobs.Script.WebHost.dll-B63D96A3A5A7520FFF9A684408E6091E7C8FB333",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ed8f1a3be4589e6c6128f1d6d1e477b2f525cac081b5e926ecfd4cfd58fcf038"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b63d96a3a5a7520fff9a684408e6091e7c8fb333"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.CodeAnalysis.Razor.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.CodeAnalysis.Razor.dll-EC090A55A44DBCF8AD08443566B81381EB7BE513",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "8d6eed549b27182439178f8ed926afe0ec7ffe212b3c67abb376cdf49276874d"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ec090a55a44dbcf8ad08443566b81381eb7be513"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Configuration.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Configuration.Abstractions.dll-10FB1C783528AE3A2B63065004714E65898D1FFD",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "4e4c7ee883e010ca08a2c4dfa15c9b95a2eead70f26a5acce332ebe07b9bf459"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "10fb1c783528ae3a2b63065004714e65898d1ffd"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Configuration.KeyPerFile.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Configuration.KeyPerFile.dll-B2F8459463EFA5F7F6ED0AA8F9CDA973C925B06A",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "30a212a91bf9061695c20c692fce8bcc2bf625934c2c7d1f6b14e48cdfbff7b5"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b2f8459463efa5f7f6ed0aa8f9cda973c925b06a"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Features.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Features.dll-07DBCE3917197DBD9E0EDF4FD0C091460F403E33",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9fee5d3b40a3bf91530c908b793583a5a49e96bb64ccef226717f0c519c34b35"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "07dbce3917197dbd9e0edf4fd0c091460f403e33"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Http.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Http.dll-55ABB71BE2F14CA224C501493E94014CA5CD3888",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "cd80937188da198fcac545c0f656535e50a6ea19330367cd8a9e7c17e41a880f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "55abb71be2f14ca224c501493e94014ca5cd3888"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Logging.Console.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Logging.Console.dll-8C55A366D34BD8E7E73B4F6ABC6420A82C4D448F",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f1272d3ece0235181a9ce0a604e9e7fce2ed9754d35a232319ddd076803c7680"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8c55a366d34bd8e7e73b4f6abc6420a82c4d448f"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Options.DataAnnotations.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Options.DataAnnotations.dll-DF16577307F3D64F60E13C8A54FC2A1BC9874549",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f0287436b8c2b5344e3b646126d329c97a9a35f45397943774a00e6fbfa01812"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "df16577307f3d64f60e13c8a54fc2a1bc9874549"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.IdentityModel.Logging.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.IdentityModel.Logging.dll-215B9C43122007C79FB180EF12573853905E7B4A",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "5de12f537fa96ec3d47e1dabcf348807da1400f0e0f5654c4b6903310d691c9a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "215b9c43122007c79fb180ef12573853905e7b4a"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.OData.Core.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.OData.Core.dll-F38FD2651A102B6B5F633790E16EEFC2D8033848",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1eeaf431ad2fbb81cb052e1d59ee9d853668df14b435bd53b3bc0ab2dbbe430c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "f38fd2651a102b6b5f633790e16eefc2d8033848"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Win32.SystemEvents.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Win32.SystemEvents.dll-AD004278F0C66CF0086C1024CE46B04852DE6ECA",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1d5bbfb227f20e866cf25f649a059b61c3f35336f69ebd19b8ede7b6e14a7414"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ad004278f0c66cf0086c1024ce46b04852de6eca"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./mscorrc.dll",
                          "SPDXID": "SPDXRef-File--mscorrc.dll-989A5CC0772EF96DEAC09209038A9BAC89EC5CD9",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "44c18b4fe8fa993b2517216f4c86a4a2b0bbefd17f47b69559cdfa85a6642ab7"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "989a5cc0772ef96deac09209038a9bac89ec5cd9"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./NuGet.DependencyResolver.Core.dll",
                          "SPDXID": "SPDXRef-File--NuGet.DependencyResolver.Core.dll-9E3CF59750C7D72E0CFAED3BDF27740C166D806D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "cbce86f51906f66930a1d0bd64afa1a03707cc5a6803ec05b86aef0ad4d765ae"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "9e3cf59750c7d72e0cfaed3bdf27740c166d806d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.AppContext.dll",
                          "SPDXID": "SPDXRef-File--System.AppContext.dll-962A66873AB0294E48DC5D9E4783643D861476FE",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "545f65ab23dfd04e34955fcf624e093c850a053040c5dba8efc95f27c944cd71"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "962a66873ab0294e48dc5d9e4783643d861476fe"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.ComponentModel.DataAnnotations.dll",
                          "SPDXID": "SPDXRef-File--System.ComponentModel.DataAnnotations.dll-4AA42F54A5EE6AD7EB278E95A496F6E6880671FA",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "591888edac94837dc3fae17273390adf1c87611277d9b2ea7c9f79cf96d6b611"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "4aa42f54a5ee6ad7eb278e95a496f6e6880671fa"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Core.dll",
                          "SPDXID": "SPDXRef-File--System.Core.dll-6F5C05DFE409E6D98FDF43AD324C9982F5F46E0F",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a25b1a94de78e5bbecc04c9606e99cad3ca46afa020dbab479eef31717f14aef"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6f5c05dfe409e6d98fdf43ad324c9982f5f46e0f"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Diagnostics.EventLog.Messages.dll",
                          "SPDXID": "SPDXRef-File--System.Diagnostics.EventLog.Messages.dll-1F2FDC21880E4FB0231A907E984B737EFD933839",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "dd5f81162b8cb78b3818c14be8a9d155ce4ce673f75f448ebcee7f9aad555485"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "1f2fdc21880e4fb0231a907e984b737efd933839"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Diagnostics.Tracing.dll",
                          "SPDXID": "SPDXRef-File--System.Diagnostics.Tracing.dll-063A2DCCCD6C657C8427E0F0310DFF0C741A5977",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "72f43440fe800a9fe9e67d86a2123e2c04bd37ddbe7506502b5fabbad8a93410"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "063a2dcccd6c657c8427e0f0310dff0c741a5977"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Globalization.dll",
                          "SPDXID": "SPDXRef-File--System.Globalization.dll-498DD71653CF1FEC20079B5303B141AA2207048A",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f8c2961d01062b28307dd59c6988858531d6d86ddb2959ed0eb61c096027b7d2"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "498dd71653cf1fec20079b5303b141aa2207048a"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.Compression.ZipFile.dll",
                          "SPDXID": "SPDXRef-File--System.IO.Compression.ZipFile.dll-B5A1A3EF460670E9BC512A577DED9E682C0C45DB",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "73b0a106d3f52099cebe2f10f226a636d20dd7bb3ce3fc65bd5705d35c3a3984"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b5a1a3ef460670e9bc512a577ded9e682c0c45db"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.IsolatedStorage.dll",
                          "SPDXID": "SPDXRef-File--System.IO.IsolatedStorage.dll-AB1E50B7FA0FEDEA27FEE2F9ED0F2E110315B795",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d36767cd00739ed7e553f108121020625677730f196e4398d3b279e307df6fb6"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ab1e50b7fa0fedea27fee2f9ed0f2e110315b795"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Linq.Parallel.dll",
                          "SPDXID": "SPDXRef-File--System.Linq.Parallel.dll-EBBD55DF1032BEC37DB81493E964CF331191D2B9",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b745330df207c40ee2b74d658f9829a81451217212e5842e6778a09e9b0963b1"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ebbd55df1032bec37db81493e964cf331191d2b9"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.HttpListener.dll",
                          "SPDXID": "SPDXRef-File--System.Net.HttpListener.dll-48A7BF39618040AEC99E3037D653541100478E6B",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "2b5907bcbc5359a83f675b51b99f2212731b5a585fa3d24eae1c57541f8abedf"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "48a7bf39618040aec99e3037d653541100478e6b"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.Security.dll",
                          "SPDXID": "SPDXRef-File--System.Net.Security.dll-E486811EF9E742BFE3650FF7F7DB0781B2EC753B",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "28d84c28ed019d78d7a7bff7db50d447b1dc45f1982b4844062f377233ac3de3"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e486811ef9e742bfe3650ff7f7db0781b2ec753b"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Numerics.dll",
                          "SPDXID": "SPDXRef-File--System.Numerics.dll-D46E325286CB7189ACE87891E88845A59C23E225",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "92038ce50d1ce084dc00cca838b9722b287aa9a6b6910dd8167854d3deea0d56"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d46e325286cb7189ace87891e88845a59c23e225"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Reactive.Core.dll",
                          "SPDXID": "SPDXRef-File--System.Reactive.Core.dll-BCDF44596F669E9EAD4B9685A17AAA37BE82BF70",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "c84082377fac0ea507394f0d7ac4e7cd5dc114b991587704c5d2e51d585b41f0"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "bcdf44596f669e9ead4b9685a17aaa37be82bf70"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Reflection.Extensions.dll",
                          "SPDXID": "SPDXRef-File--System.Reflection.Extensions.dll-5D159045FF1EDC22A9F7411A9F9E4B8AB61F82E1",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "cbd28134caaf32aa546c4aa9bf3cbcc99f390783cb9bc919427dae33ff2ae4f3"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "5d159045ff1edc22a9f7411a9f9e4b8ab61f82e1"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Runtime.CompilerServices.VisualC.dll",
                          "SPDXID": "SPDXRef-File--System.Runtime.CompilerServices.VisualC.dll-911E564226EA9C6A4D6184A244E7064FC8877795",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e6868cc6dff9484398b9af0bef860d2dd772a61d25e936a8ca77a97885c7f283"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "911e564226ea9c6a4d6184a244e7064fc8877795"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Runtime.Numerics.dll",
                          "SPDXID": "SPDXRef-File--System.Runtime.Numerics.dll-E710159EDF99F7DBE046716F70307CB7D62A4277",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f571787b4425c89c10480a3529db589cb6100ac9c8eb5e5d840045253c79c275"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e710159edf99f7dbe046716f70307cb7d62a4277"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Security.Cryptography.Algorithms.dll",
                          "SPDXID": "SPDXRef-File--System.Security.Cryptography.Algorithms.dll-2B48822F64D13BDF4C74BA6812FCCE9E88A8135E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "676cf80eb312b0951c76d29be42c349cc71a7dd5dd544d3dbe3b2193d2307a42"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "2b48822f64d13bdf4c74ba6812fcce9e88a8135e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Security.Cryptography.X509Certificates.dll",
                          "SPDXID": "SPDXRef-File--System.Security.Cryptography.X509Certificates.dll-8DE25C84496121222A74390E951BA47CAA6206AF",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "04252f79ca457630840cdfd7c45e06832563b7905a42ae0c2dcb56c4bc3eac89"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8de25c84496121222a74390e951ba47caa6206af"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.ServiceProcess.dll",
                          "SPDXID": "SPDXRef-File--System.ServiceProcess.dll-3B784FAB584E41D62F072F6779046C291574A8FA",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9a0846026cc3d196cd35f89c5d165622c9ffaa71b869bcb51cfe1c442575df00"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3b784fab584e41d62f072f6779046c291574a8fa"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Threading.dll",
                          "SPDXID": "SPDXRef-File--System.Threading.dll-F35B5B16A030EA1C08E3D3FAA456782B384F541D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e1f4c118ffcfc1e8a0b72cb0bdb92ea8c5ef11fee1f6e0f1e236af8d8e5dd5b9"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "f35b5b16a030ea1c08e3d3faa456782b384f541d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Threading.Timer.dll",
                          "SPDXID": "SPDXRef-File--System.Threading.Timer.dll-8760F4E0970CAFA164927245CA781E57F6E9CD84",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "fbbecec4541adf7af0658c5efe87feac235afc364f40f3afa69457f414e9f0a7"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8760f4e0970cafa164927245ca781e57f6e9cd84"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Xml.dll",
                          "SPDXID": "SPDXRef-File--System.Xml.dll-15A5AFF0C450F1CE833F02AA9DC64547E6CD6AD5",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b39d09d5a58bea8613f1809f7b14a43a02e3bf590efdb895cda23e16fce7b562"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "15a5aff0c450f1ce833f02aa9dc64547e6cd6ad5"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Xml.XPath.XDocument.dll",
                          "SPDXID": "SPDXRef-File--System.Xml.XPath.XDocument.dll-C6DD725F18988C53D397409BA89E2558D80F0893",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "da2129fed64e6b0142af8574ce4ab3cdca7bdd135de29576a869c1071cc66406"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c6dd725f18988c53d397409ba89e2558d80f0893"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./cs/Microsoft.CodeAnalysis.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--cs-Microsoft.CodeAnalysis.Scripting.resources.dll-6D74005A30F9A3F08D7B48605F9AB6342F813FEA",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "25fa400177bb0b0b5300db901f9170d682784bc09f57a52868d81cd04117dada"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6d74005a30f9a3f08d7b48605f9ab6342f813fea"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./es/Microsoft.CodeAnalysis.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--es-Microsoft.CodeAnalysis.Scripting.resources.dll-D89E2F4281931F1D783831D47CD2E6F65922879E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "8d9816dcc595966153d273afd75d3e57c612e2b0c6df81ca4275c4c3c3d51d59"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d89e2f4281931f1d783831d47cd2e6f65922879e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./it/Microsoft.CodeAnalysis.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--it-Microsoft.CodeAnalysis.Scripting.resources.dll-25EAF43799F7648C3CFD1042C0100DB3900B5756",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b80681233fd7cea09c96904283787946bfea335ff3bd5225535b6f402ea6f5ba"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "25eaf43799f7648c3cfd1042c0100db3900b5756"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./ko/Microsoft.CodeAnalysis.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--ko-Microsoft.CodeAnalysis.Scripting.resources.dll-44BC63926927C05292F6B27B53F1DDEE4FDAF563",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "c27d65ab4c95d31e0bf26ba70ecd315fd10ec58ac3ba3950fe4884b6d3cc89f1"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "44bc63926927c05292f6b27b53f1ddee4fdaf563"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./pt-BR/Microsoft.CodeAnalysis.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--pt-BR-Microsoft.CodeAnalysis.Scripting.resources.dll-938AE8F7F61DA9FFABB1B1B41D52146E0F75CED9",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "06aa4e755696ccb2c144cadfea9d158dd7c87a6be357db36b44e189f7b5ef1a9"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "938ae8f7f61da9ffabb1b1b41d52146e0f75ced9"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./templates/net-isolated/itemTemplates.4.0.2848.nupkg",
                          "SPDXID": "SPDXRef-File--templates-net-isolated-itemTemplates.4.0.2848.nupkg-06BDCF077AD6509DDB8C707A44771855E5DEF70A",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "cb4245c9c459dcc4831aa169db687aed4d166e3c25c8b016e4acd94cfa6b08ab"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "06bdcf077ad6509ddb8c707a44771855e5def70a"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/markers.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib-markers.py-F1EC9284AB565840B482D0CF5247700653989973",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e807377027c504445ec621125883979a0f9aa483fc9767ac69f3525f728ccbef"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "f1ec9284ab565840b482d0cf5247700653989973"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/w32.exe",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib-w32.exe-525DD15CDEEC20966D61C5F0A81667CD931349CB",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "949b6765d794c53656c9afc45b90d9a2cfcae6bb30444086b29225f19242217b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "525dd15cdeec20966d61c5f0a81667cd931349cb"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/_backport/tarfile.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib--backport-tarfile.py-4133DAC6FF6D37EA05357CA4B6425704DD5BAD41",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "221a7bad745c8db20ac3c08e9bdc1278f57d0111976d217d8065c0327d90f8a5"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "4133dac6ff6d37ea05357ca4b6425704dd5bad41"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./zh-Hans/Microsoft.CodeAnalysis.resources.dll",
                          "SPDXID": "SPDXRef-File--zh-Hans-Microsoft.CodeAnalysis.resources.dll-A0A87FC50579F6D9E8B9BEFA04BFD62342F422D6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "77664b2dc33a9df188c6a1dbe89f2afbb9cb17d0a5b9a643cdc09a63efb994d7"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a0a87fc50579f6d9e8b9befa04bfd62342f422d6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-debug-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-debug-l1-1-0.dll-038648798892203B506AB4664BAECA25F78BC43C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "092b72832c47f9c4edcde61f1a111c20eb73452984e0a6109482de74eb03c34d"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "038648798892203b506ab4664baeca25f78bc43c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-interlocked-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-interlocked-l1-1-0.dll-F5BF8B29FA5C7C177DFEC0DE68927077E160C9AB",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "fbb9032835d0d564f2f53bbc4192f8a732131b8a89f52f5ef3ff0daa2f71465f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "f5bf8b29fa5c7c177dfec0de68927077e160c9ab"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-profile-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-profile-l1-1-0.dll-C10839E941444ED79C2314F90DA34E5742F4E514",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "5e6ad9502c8411f29bc072efd08c4fcd09bc3367814269deda74a78536fb8375"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c10839e941444ed79c2314f90da34e5742f4e514"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-crt-conio-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-crt-conio-l1-1-0.dll-BB69665B3C8714D935EE63791181491B819795CB",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "966ddbf59e1d6c2a80b8abbf4a30d37475de097bf13fb72ba78684d65975cd97"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "bb69665b3c8714d935ee63791181491b819795cb"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-crt-private-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-crt-private-l1-1-0.dll-4951CE111CA56994D007A9714A78CDADEEB0DACF",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "be7901aa1facea8e1fd74a62bde54cc3bd8e898b52e76fabb70342b160989b80"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "4951ce111ca56994d007a9714a78cdadeeb0dacf"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Autofac.dll",
                          "SPDXID": "SPDXRef-File--Autofac.dll-9A8922A8F1813A3E22CA054B9F0DEC8DC82BC69D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "3acbb1f4a7fbc03bb858aa5038c0065068a5c7b5a68c0446b3ed8b26d9c42a79"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "9a8922a8f1813a3e22ca054b9f0dec8dc82bc69d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Colors.Net.dll",
                          "SPDXID": "SPDXRef-File--Colors.Net.dll-CC94B13CAC9B1C594CA59CB008B9F48A1A6DCFD6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "8e6eb6f37b98ec55887bb0f2f6c3ad1be57a056addc9d4103605d70628533c69"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "cc94b13cac9b1c594ca59cb008b9f48a1a6dcfd6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./func.deps.json",
                          "SPDXID": "SPDXRef-File--func.deps.json-F58F67AE3220423A163C6B9436593C25CCDD206B",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f46e53ad5f3c0e8cc460fb4784b741700ac7ad8c805d73b436e5a686925eff45"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "f58f67ae3220423a163c6b9436593c25ccdd206b"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Grpc.AspNetCore.Server.ClientFactory.dll",
                          "SPDXID": "SPDXRef-File--Grpc.AspNetCore.Server.ClientFactory.dll-CFAC43ABB038AAD558D886275AD92EC9CC9C6163",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "8f175ab941bbf6084fc9733329ea0e505651746735ca3a73ad3b7027598fd59f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "cfac43abb038aad558d886275ad92ec9cc9c6163"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./ImpromptuInterface.dll",
                          "SPDXID": "SPDXRef-File--ImpromptuInterface.dll-27272CC28F5D5245FA43543CDF772E09CABDADED",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b7bde17964d7d4f7f5543981090a545eabaa3763461fc919c6d6f909e7e398df"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "27272cc28f5d5245fa43543cdf772e09cabdaded"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.ApplicationInsights.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.ApplicationInsights.dll-18DD61FDB5CF2B0570D0420910E380A969E06CC8",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "325d020810ee60d28b8292eaa282bf21c6ccb202c96a8367c7b9f6ce237e1a03"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "18dd61fdb5cf2b0570d0420910e380a969e06cc8"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Authentication.OAuth.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Authentication.OAuth.dll-30DF3680880A931FA5EDE9AEC2FF86F08EA51AF9",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e48cf137b81569033d4554531ba0fb98d7e98e77c04cb2a3cfb3b5b3ef1138af"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "30df3680880a931fa5ede9aec2ff86f08ea51af9"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Connections.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Connections.Abstractions.dll-07EE64F742F1B731B61D3A778235283E29D21444",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e4df4ff4c8a864667e9d7dc188d2bf51a61873a4623190505457cf317927bb46"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "07ee64f742f1b731b61d3a778235283e29d21444"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Diagnostics.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Diagnostics.Abstractions.dll-CD89ABA3D441B3141B73E11DC1516F11D1385684",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f23524b8540cf2066760d81dec6d45c7d4cdee2793e582345b782d2acce72df8"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "cd89aba3d441b3141b73e11dc1516f11d1385684"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Html.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Html.Abstractions.dll-6383C5CCE827D8F4D8573CBA692F9D18B0B0DCA8",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "10c1da4cf82b871c7e1ac6d20329826c0ed9b61914a27dbc2f70a23b376ca4fd"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6383c5cce827d8f4d8573cba692f9d18b0b0dca8"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.HttpLogging.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.HttpLogging.dll-0B39C2003E6D20A5B8D07A000C1C8FC58096B7CE",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "647d8a89dd0790008038d1e84c55f4732a3434cbfb414176259513399a290a38"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "0b39c2003e6d20a5b8d07a000c1c8fc58096b7ce"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Mvc.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Mvc.Abstractions.dll-15FDA2FA991D78E452C7C5F183B1F24933B757A4",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9719e189eb835384bdd543d25833a6150a990e18257ff0cf36e98d1dd727d90c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "15fda2fa991d78e452c7c5f183b1f24933b757a4"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Mvc.Localization.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Mvc.Localization.dll-456253EF65E2A9818454F1091356B2854DE411E5",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e564dbb14a96b72ce4a3d7c7e917ef3eac24ce6ede379f83ed74775fc01bb54a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "456253ef65e2a9818454f1091356b2854de411e5"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Razor.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Razor.dll-BECE4327D7ADDEC10782B89D3CAAF89D558A9705",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9a8935512b2ab9f5955da6e495ee973149359194e89cf0f70d777344ac696568"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "bece4327d7addec10782b89d3caaf89d558a9705"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Routing.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Routing.dll-07C7A0D550DFE383EC6EED58306AC3006DABA7AE",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d862b1fa3b9078a62cb861b990e898ee3c6a87540454b594586aa7a4fc24872f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "07c7a0d550dfe383ec6eed58306ac3006daba7ae"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Session.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Session.dll-B4987654FCD777005B0115DDD738E59C6231B174",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "2e6de2fa867a348e7ec11f19b83604e813a0fbe60d0d58c1c6ce5004aa78aa31"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b4987654fcd777005b0115ddd738e59c6231b174"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.AppService.Middleware.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.AppService.Middleware.dll-0EF7DDABAEDB8084C05BF67759858242AA63A639",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "fc6f43c53d8c4b44cff9c0b31c2ec416e13e5f52255f480c738736d8cd1a4ef1"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "0ef7ddabaedb8084c05bf67759858242aa63a639"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.DocumentDB.Core.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.DocumentDB.Core.dll-A575A56D1AE3FF3D949A068A12D5FC8F14E643A2",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "7b82872f133391df498178f9fc479bc6770f74846ac12693447071cfea51aa53"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a575a56d1ae3ff3d949a068a12d5fc8f14e643a2"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.WebJobs.Host.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.WebJobs.Host.dll-73F166A0A3E3A61C8E7E9785F5990B3BDD963813",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ed35d9e10966ca7282733685c16178bf6afec29d0d09fc1cbc46704dd5a2efcc"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "73f166a0a3e3a61c8e7e9785f5990b3bdd963813"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.WebSites.DataProtection.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.WebSites.DataProtection.dll-F8B566A120C35E9EF02D5E9E1C15FB53EA13853F",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "cfd12ce43ce4a4716550380a78f7d43164da50dafb025acae1b2b51f340e0ef0"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "f8b566a120c35e9ef02d5e9e1c15fb53ea13853f"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.CodeAnalysis.Scripting.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.CodeAnalysis.Scripting.dll-9BDEABECDF7B4FDF1B9D65963FCAC940E13D0CD8",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a8e23b9d08c502ed0f1138854dabf362893aa707590fd053b5dac6ccfdaf6923"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "9bdeabecdf7b4fdf1b9d65963fcac940e13d0cd8"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Configuration.Binder.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Configuration.Binder.dll-0B55CD974EC8628EE98387EA285EC33F6C92E4E3",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e83abe7232b3b520a23b7d465f13ae0310b75d90810498513046bf0c2209dd32"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "0b55cd974ec8628ee98387ea285ec33f6c92e4e3"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Configuration.UserSecrets.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Configuration.UserSecrets.dll-8347A85E2D9CD04B0B05A7526113860C39F7F703",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "99674b048e2ca88b2a4a4872e5e4dce1d1fd24c1636d2a3b7b8db7ab21fdfeed"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8347a85e2d9cd04b0b05a7526113860c39f7f703"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.FileProviders.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.FileProviders.Abstractions.dll-90EBAE37E52DAB1532D185D7912F64F8DBCF74E6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "cb49cbbdf016d5ed1436b83418705caca6207757874e97ede93cb3892267dc1c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "90ebae37e52dab1532d185d7912f64f8dbcf74e6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Identity.Core.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Identity.Core.dll-FABF0361F21695A59871F671528BCC63EE5F6422",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "63b950e0a02dec43179bdd3ae8c82529904ce2954a63269ce455e76fd5f33dde"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "fabf0361f21695a59871f671528bcc63ee5f6422"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Logging.Debug.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Logging.Debug.dll-88DF1AABA4FD72EFA5191F1573DECDD6F9C29ED3",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "219315055e50171e2697e13e8ad3bf711baaa82cc258efc8e9d5a16adc30dd22"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "88df1aaba4fd72efa5191f1573decdd6f9c29ed3"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Options.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Options.dll-1BE084D4BC73FF222F877297B47EE566FDE5C288",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "6ca433c7a7f6cca367ec0b621d0ac7f48508bc31804b407504e630039eb07c07"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "1be084d4bc73ff222f877297b47ee566fde5c288"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.IdentityModel.Protocols.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.IdentityModel.Protocols.dll-6B9C4B464D59CDA9B5AD9630E16464E89F8B6FE3",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ac1f9879b7077a6fa9893dab92cd7af7b20f2f761a983941d2d184912b826908"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6b9c4b464d59cda9b5ad9630e16464e89f8b6fe3"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.OData.Edm.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.OData.Edm.dll-B9EEEAD03A96FD6D4CDA8D6A267C73031439CFEB",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "92496b441126eaf6581d824641ad230f323e3f8f883100b2e8d3ea36aeef0b99"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b9eeead03a96fd6d4cda8d6a267c73031439cfeb"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.WindowsAzure.Storage.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.WindowsAzure.Storage.dll-D8BFF5E67151DC89815176277E24CF2A9D52CE77",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "823f175a8be8397b4ac116f9ba9f137938de33fd8d1fc9ad663550046594d949"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d8bff5e67151dc89815176277e24cf2a9d52ce77"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./msquic.dll",
                          "SPDXID": "SPDXRef-File--msquic.dll-91EFF42F542175A41549BC966E9B249B65743951",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "3d6d6e7a6f4729a7a416165beabda8a281afff082ebb538df29e8f03e1a4741c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "91eff42f542175a41549bc966e9b249b65743951"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./NuGet.Frameworks.dll",
                          "SPDXID": "SPDXRef-File--NuGet.Frameworks.dll-F4F9D9FCBC5F1B69B7FDD219C132785B318B15FA",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "bd02c5276079e01ab54291471ce190f2b70cfadeda201b9082db27c6036274b7"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "f4f9d9fcbc5f1b69b7fdd219c132785b318b15fa"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Buffers.dll",
                          "SPDXID": "SPDXRef-File--System.Buffers.dll-836DD7E9D82C91DA29917A372F23FE8F4A2D7C66",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "870857cea502c2d23a8740e2aefc5cad052bbd7327c928038fb6cd00b11d55f9"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "836dd7e9d82c91da29917a372f23fe8f4a2d7c66"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.ComponentModel.dll",
                          "SPDXID": "SPDXRef-File--System.ComponentModel.dll-E8F5CBA035C630BED34D67B18EDF34FC69853E45",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "69cabcd6a3a87acb342371661236c65dde7b57bfb26249264ed31857137c45c4"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e8f5cba035c630bed34d67b18edf34fc69853e45"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Data.Common.dll",
                          "SPDXID": "SPDXRef-File--System.Data.Common.dll-73CF957710BF85D2CA1169F8E3BDCCC70D2CC604",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "8f74653f0ff14e0f3aceaf6905bc2a4c43814edcbc46442f37417a4fb3873189"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "73cf957710bf85d2ca1169f8e3bdccc70d2cc604"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Diagnostics.FileVersionInfo.dll",
                          "SPDXID": "SPDXRef-File--System.Diagnostics.FileVersionInfo.dll-5ACCEED09AF62055F595C16184BEE20BAC22C983",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "762b44eb3ec35c0feb9d9bcc2450727f6bf343a4f8b18ec1f305968361071139"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "5acceed09af62055f595c16184bee20bac22c983"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.dll",
                          "SPDXID": "SPDXRef-File--System.dll-DD2AA17205A94F3C156FA16EEF1D949017415B1A",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "4ca5b3ba770fcd84c28817c4865f1f02bdd53847bf052db812ba1224c53f6cd4"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "dd2aa17205a94f3c156fa16eef1d949017415b1a"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Globalization.Extensions.dll",
                          "SPDXID": "SPDXRef-File--System.Globalization.Extensions.dll-8E87E2BB2473D4257043DCF1BF7F80B93E461E2D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "fcd7e8ee85fbec6e7f0d150b42a00d57239b66adc6d215a5402978810b3372f1"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8e87e2bb2473d4257043dcf1bf7f80b93e461e2d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.dll",
                          "SPDXID": "SPDXRef-File--System.IO.dll-35B660E31247269AB7F984FDDB76600A1AC23448",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1141311c99242744920a176a9ab0468483fc435652a637a401ba8deb4752349c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "35b660e31247269ab7f984fddb76600a1ac23448"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.MemoryMappedFiles.dll",
                          "SPDXID": "SPDXRef-File--System.IO.MemoryMappedFiles.dll-6E4F3F39B14D91AFD378155AFF1019455F96BBA7",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d0c915ea7d7a680e29c603f83e7d802e0afbe928722e503af998c36c9687ca82"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6e4f3f39b14d91afd378155aff1019455f96bba7"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Linq.Queryable.dll",
                          "SPDXID": "SPDXRef-File--System.Linq.Queryable.dll-903C835424D71CC76DE24C5077D513995C82601C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "5fd9f0c41e115a3a43c92ba5aab88b185c38c13c327b506021cc44e06edf5820"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "903c835424d71cc76de24c5077d513995c82601c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.Mail.dll",
                          "SPDXID": "SPDXRef-File--System.Net.Mail.dll-BBECEEA7E942A568E5827D2CF2A4A58FC36DD852",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9c1d6314b6e3d6363b1f2275a5d4443da3578a2577abb9a81996033956907153"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "bbeceea7e942a568e5827d2cf2a4a58fc36dd852"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.ServicePoint.dll",
                          "SPDXID": "SPDXRef-File--System.Net.ServicePoint.dll-CFCBB72616607D07B7E7BCE08035688D9CFB4DBD",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e568ad50dec02f0d9e47f70451582dff6dfe1d8de3801fd0c1e51c7a78f91c1c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "cfcbb72616607d07b7e7bce08035688d9cfb4dbd"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Numerics.Vectors.dll",
                          "SPDXID": "SPDXRef-File--System.Numerics.Vectors.dll-87104D6868D352AC143F684D9BC960E1A02273BE",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e9b9adc46bc2b0bfb9badaed254fe5247fdec130710854e93ab8e3ac8ea5763c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "87104d6868d352ac143f684d9bc960e1a02273be"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Reactive.dll",
                          "SPDXID": "SPDXRef-File--System.Reactive.dll-624D34571FA15762AB38A01E94E74FC26250706C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "2b6c31dfb1fc6019a42a007ed0e5e00574de6ea0c47fed0ca282bf3bb2771b0c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "624d34571fa15762ab38a01e94e74fc26250706c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Reflection.Metadata.dll",
                          "SPDXID": "SPDXRef-File--System.Reflection.Metadata.dll-0837BF09C51C6EE881CC6D2461A5AE1FB46E1610",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e5b5352a40edbb3f6eca227dfba5bd1c82380a6d720f7a0242ce3e82af716d04"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "0837bf09c51c6ee881cc6d2461a5ae1fb46e1610"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Runtime.dll",
                          "SPDXID": "SPDXRef-File--System.Runtime.dll-E30747DAC5C971095C444AE48A67E5AA602EF8CF",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1d0ce76eba87465bf72f2ef6c94dddd5899f96d6a92f82c638ac30ea2d41a792"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e30747dac5c971095c444ae48a67e5aa602ef8cf"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Runtime.Serialization.dll",
                          "SPDXID": "SPDXRef-File--System.Runtime.Serialization.dll-974B01E30F2246EF57C0A8303A6ADC56A0C36BA4",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "5da90268e105cb2351876a3e2341f683b2eb7eddff18b06811b19b273f680f08"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "974b01e30f2246ef57c0a8303a6adc56a0c36ba4"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Security.Cryptography.Cng.dll",
                          "SPDXID": "SPDXRef-File--System.Security.Cryptography.Cng.dll-6E65EB990A2A36AD01F343E1D806CA12DBBFD568",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "2ba85c824285959874486d557790dcb0caecb9135f7241b52a92af2650711a0a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6e65eb990a2a36ad01f343e1d806ca12dbbfd568"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Security.Cryptography.Xml.dll",
                          "SPDXID": "SPDXRef-File--System.Security.Cryptography.Xml.dll-AA91A619AAADC3992DA391137EDD541F2961EA95",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "0bf056ffd94808d9772fa49f808f54d45caeede5074b4cd6191f9a4e822ea4fa"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "aa91a619aaadc3992da391137edd541f2961ea95"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Text.Encoding.CodePages.dll",
                          "SPDXID": "SPDXRef-File--System.Text.Encoding.CodePages.dll-073C037A7C0ADCA49CBBC4C36DD454334AE0912D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "2e1df9fc762189c7a06b35902131d55996e3acec853fbb12c5c01b7ce99fe386"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "073c037a7c0adca49cbbc4c36dd454334ae0912d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Threading.Overlapped.dll",
                          "SPDXID": "SPDXRef-File--System.Threading.Overlapped.dll-E9449D9EF552CADE661D0432F2DDD04FA8D81312",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "538784d069945e2dcfd35fd283179bc23efa519e4de1110c65a64b774288bd60"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e9449d9ef552cade661d0432f2ddd04fa8d81312"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Transactions.dll",
                          "SPDXID": "SPDXRef-File--System.Transactions.dll-7A4FF6DB3E8CF44C2FBB37AB53E740437E8F3E75",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e2cffd492be591456495607a1a80cfd7e5ac6fedb60d7664fdc4426177321565"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "7a4ff6db3e8cf44c2fbb37ab53e740437e8f3e75"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Xml.Linq.dll",
                          "SPDXID": "SPDXRef-File--System.Xml.Linq.dll-5EF31054B32247E8AAEC7479EC9222529793104B",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a97042ba52bae1c1f16c6c4a8b8a37ffabfd7a852592b081f41943860003e9f8"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "5ef31054b32247e8aaec7479ec9222529793104b"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./ucrtbase.dll",
                          "SPDXID": "SPDXRef-File--ucrtbase.dll-EBEE2827B5CB153CBBB51C9718DA1549FA80FC5C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "c04daeba7e7c4b711d33993ab4c51a2e087f98f4211aea0dcb3a216656ba0ab7"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ebee2827b5cb153cbbb51c9718da1549fa80fc5c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./de/Microsoft.CodeAnalysis.CSharp.resources.dll",
                          "SPDXID": "SPDXRef-File--de-Microsoft.CodeAnalysis.CSharp.resources.dll-4E1EDAFAD232E4E2DD69F832DA187E73F2695FF3",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "73606541059a71f81c6d87cf2d7c775402d9cf7a517c1f8893c8f0c788b71181"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "4e1edafad232e4e2dd69f832da187e73f2695ff3"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./fr/Microsoft.CodeAnalysis.CSharp.resources.dll",
                          "SPDXID": "SPDXRef-File--fr-Microsoft.CodeAnalysis.CSharp.resources.dll-1D2BAC7B8CE1D50C914493924213566B100B1D02",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "5018ebd677cee57a713afdd77a87b9b097d8f34b2ebcef686e33987b251498ea"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "1d2bac7b8ce1d50c914493924213566b100b1d02"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./ja/Microsoft.CodeAnalysis.CSharp.resources.dll",
                          "SPDXID": "SPDXRef-File--ja-Microsoft.CodeAnalysis.CSharp.resources.dll-1D76CC1477E19B71F70BF0D13CA439CB8BD29FAC",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e6f9b46b23336350f82a1c7ee5f527c7def23b2c75fde317efbd9eafff263006"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "1d76cc1477e19b71f70bf0d13ca439cb8bd29fac"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./pl/Microsoft.CodeAnalysis.CSharp.resources.dll",
                          "SPDXID": "SPDXRef-File--pl-Microsoft.CodeAnalysis.CSharp.resources.dll-28F9F04DA3AE152FA0315025FC75C9271306053B",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "6a3503dc4079c916d4961ef891a78a639007862bdde3fa05fe4b539e1ca1cc3f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "28f9f04da3ae152fa0315025fc75c9271306053b"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./ru/Microsoft.CodeAnalysis.CSharp.resources.dll",
                          "SPDXID": "SPDXRef-File--ru-Microsoft.CodeAnalysis.CSharp.resources.dll-4782E6E8FB65747932DBDEC751AE5BD7801B05D8",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "0479dbed07553052c75e0f26fb4e9b1b35e189f869061dd862c15ea62663ad26"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "4782e6e8fb65747932dbdec751ae5bd7801b05d8"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./templates/net-isolated/projectTemplates.4.0.2848.nupkg",
                          "SPDXID": "SPDXRef-File--templates-net-isolated-projectTemplates.4.0.2848.nupkg-3D5375D462B0E37F2C43A88A6605501544F04081",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "bb88742fc83cd7357a213e787609b6a6556f74ce7638e4db26519f1ca7c21ddf"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3d5375d462b0e37f2c43a88a6605501544f04081"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/metadata.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib-metadata.py-BC1DB6F2BFEDEE3060A0CCFD944A01CE412E6E15",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "3a16c22a67f996cc04f2e9d6068a48d618fbb51a47a7865b16f53877a68010c3"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "bc1db6f2bfedee3060a0ccfd944a01ce412e6e15"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/w64.exe",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib-w64.exe-B10D53DCCEC179109AFF61B86ECCA65BE816F3C4",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d1a473a0dd813bd3565b810dcb8ff8bc7907478a994c564d55200925894e0d32"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b10d53dccec179109aff61b86ecca65be816f3c4"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/_backport/__init__.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib--backport---init--.py-3BB82D0AFA4311205C0384CA0FBD4E0ED65BE296",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "6ea4bf753387eae5bd88681dd2ecdfa4f8e8eaf678c693d9ee4c9f649daf35ac"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3bb82d0afa4311205c0384ca0fbd4e0ed65be296"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./zh-Hans/Microsoft.CodeAnalysis.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--zh-Hans-Microsoft.CodeAnalysis.Scripting.resources.dll-5FDE8C6B8297AE6C053BBB57551EA299D73F1A6A",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "325eae874b36ae71699dbace9729587fe147d990ac0eb0056b659138db1fdb6d"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "5fde8c6b8297ae6c053bbb57551ea299d73f1a6a"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-errorhandling-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-errorhandling-l1-1-0.dll-7DFAB7AD873544F627B42C7C4981A8700A250BD4",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "13bc8b3f90da149030897b8f9f08d71e5d1561e3ae604472a82f58dab2b103f9"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "7dfab7ad873544f627b42c7c4981a8700a250bd4"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-libraryloader-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-libraryloader-l1-1-0.dll-68ED7B6B5191F53B50D6A1A13513DB780AB19211",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e9a3d7f8a08ab5bc94acb1ec1bffda90469fec3b7eecdf7cf5408f3e3682d527"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "68ed7b6b5191f53b50d6a1a13513db780ab19211"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-rtlsupport-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-rtlsupport-l1-1-0.dll-B76B19FE4D3D5D26D2DEE1983D384E26D961180E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "40eb38d84dfd13c8a58211b8273c4b4965148742f08eb6fe8b0830392c37abc1"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b76b19fe4d3d5d26d2dee1983d384e26d961180e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-crt-convert-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-crt-convert-l1-1-0.dll-6A1FF3405277250A892B79FAED01DCDC9DBF864A",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "14694879f9c3c52fbd7dde96bf5d67b9768b067c80d5567be55b37262e9dbd54"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6a1ff3405277250a892b79faed01dcdc9dbf864a"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-crt-process-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-crt-process-l1-1-0.dll-C10A5360AD5E340D59C814E159EA1EFCBF5BF3EE",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "4166a32551989f960dac7c0e296ffb28092f45f6539e7c450fa04bf17612be73"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c10a5360ad5e340d59c814e159ea1efcbf5bf3ee"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Azure.Core.dll",
                          "SPDXID": "SPDXRef-File--Azure.Core.dll-01FC61E3F0D31FDC4D444EFAED23A22451890C24",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9fdf65a3649bd909a2ec6182ed57a871ff8cef4e17469f1ff8f057969b7d5bcc"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "01fc61e3f0d31fdc4d444efaed23a22451890c24"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./coreclr.dll",
                          "SPDXID": "SPDXRef-File--coreclr.dll-51E46B2D100C88297160D21D904854F8B6028157",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "fb21eafc439a549ee6ed7239daec74a36974d09e9358696c88fbc19a3d9c10a1"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "51e46b2d100c88297160d21d904854f8b6028157"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./func.dll",
                          "SPDXID": "SPDXRef-File--func.dll-27527A8259E549E64E4AADA4174219F4C0B3A659",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "6b12882ae5c9c8891e46e3ba6758facd60426b6ca19f2c21b10b796aacf0f2db"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "27527a8259e549e64e4aada4174219f4c0b3a659"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Grpc.AspNetCore.Server.dll",
                          "SPDXID": "SPDXRef-File--Grpc.AspNetCore.Server.dll-A4BE4DDF2A41B6568E5586B7751797A240CC8C67",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "805ff980bb3163cfdc657a5c829d7caa7f436834ec285fd664f1bfe17c7cee13"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a4be4ddf2a41b6568e5586b7751797a240cc8c67"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./libMonoPosixHelper.dll",
                          "SPDXID": "SPDXRef-File--libMonoPosixHelper.dll-FC5CC699DB7C6ECF1CF511219D9CCAB88EB50AA8",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b16f77c155a36559a44da32e17e0bf63d899db0bb48c6590bc8eba7bb0ff87a8"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "fc5cc699db7c6ecf1cf511219d9ccab88eb50aa8"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.ApplicationInsights.SnapshotCollector.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.ApplicationInsights.SnapshotCollector.dll-C48A9983915B9D2849519C79C5E08CDC656E1FEB",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "bb2678c02c491bdb49e445070ac2ac8cb62391b54cb148d9dc66a7bf3fe66f20"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c48a9983915b9d2849519c79c5e08cdc656e1feb"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Authorization.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Authorization.dll-1AE7B895450DE10D742B58A71746716B3F816004",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "34a051c3a1bbf81fbc0a1fe68827ec119b72c0aad20318666dc6f1b27b37c3d3"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "1ae7b895450de10d742b58a71746716b3f816004"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.CookiePolicy.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.CookiePolicy.dll-A493BF5780504C092F33C74D819A794D36C90C79",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e483ae5f1348d0af9f2829a9e64e94d1aa8192047ed07a02ae8ead6f48534bf5"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a493bf5780504c092f33c74d819a794d36c90c79"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Diagnostics.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Diagnostics.dll-CC1098E6BD0C1E47685E9C3F7939A9915BF102DA",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b60380cb7d7a389247b80c58af89205f8bc3095ba714bcd339c9780bc97d05fe"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "cc1098e6bd0c1e47685e9c3f7939a9915bf102da"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Http.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Http.Abstractions.dll-ECE47C9EC607DC7C00C6F24F56A6221962328B03",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "3344d836d19b0565324dfe73b5d89436d99666a2bf502db56827d0980fecc1a3"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ece47c9ec607dc7c00c6f24f56a6221962328b03"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.HttpOverrides.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.HttpOverrides.dll-000E74840DB43A6141881F97CB3936D21ABB8CCF",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "335b9e290ec026674d0acae145d488ce0c8d5bc51be301f371e4eae4e05b97c2"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "000e74840db43a6141881f97cb3936d21abb8ccf"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Mvc.ApiExplorer.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Mvc.ApiExplorer.dll-B7AE887B3C9E5F42A595D8939C59DD99AF15CC55",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1b9489c00bccd547d55764a89776cf7cf3b49017fe713adbcf1311aaaefe48f7"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b7ae887b3c9e5f42a595d8939c59dd99af15cc55"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Mvc.NewtonsoftJson.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Mvc.NewtonsoftJson.dll-C99D621C7797DAE0B0121CEF96AFA4F78707ADC2",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "6df9d89a9554165b4fe8acb2fcc884f3070edb046850aa9570bc649c32bcedcd"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c99d621c7797dae0b0121cef96afa4f78707adc2"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Razor.Language.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Razor.Language.dll-3BC93A301DFAD17D6314800F95ABFAD1F361A8D6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "5e4236fff799b2bc95e287536581108f0980920db97d37f0f242e5924d97b8e7"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3bc93a301dfad17d6314800f95abfad1f361a8d6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Server.HttpSys.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Server.HttpSys.dll-26873AA615E855FA9FA0F8318C86697BC34280B9",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "c598dbf9091591eaa9d484d688447bbe1d1de4f7e0702e6d23e2a5ceb598b180"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "26873aa615e855fa9fa0f8318c86697bc34280b9"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.SignalR.Common.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.SignalR.Common.dll-18E1D7CBFD940A95D486F62FD4478791242E35E5",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "5d50dba5478d331077ab139094bcef4c2ddc312eea42936d87a84e2b0366f83f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "18e1d7cbfd940a95d486f62fd4478791242e35e5"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.AppService.Middleware.Functions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.AppService.Middleware.Functions.dll-AF203FF89C670419CAD2A3CA9FCECB72167BB43E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e0dd33b60ebe256b390ac1529dbd40da601edb28e88c29da8f00ea377e85b940"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "af203ff89c670419cad2a3ca9fcecb72167bb43e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.KeyVault.Core.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.KeyVault.Core.dll-8CC82B3DFB084FBC61F08A60F03129A16C60247C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "76c243fbc55b2b9f9a65cbb660620ed0cd563d11fd80acb96c64f9aebf81643a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8cc82b3dfb084fbc61f08a60f03129a16c60247c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.WebJobs.Host.Storage.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.WebJobs.Host.Storage.dll-109EC652CD576D174217B7D058D69255C9E1482C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "06eb4bad64f12f54ada31560b57be4754df8b07cdec2bac52f60f21005c1be1b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "109ec652cd576d174217b7d058d69255c9e1482c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Bcl.AsyncInterfaces.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Bcl.AsyncInterfaces.dll-885973B3CEA40A9ACEBD90E8947EBE49EE4B1B54",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "11c0e8fc6419910ace4f55ddd2330f1373704f996c32ae4336c3f11d589d2c34"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "885973b3cea40a9acebd90e8947ebe49ee4b1b54"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.CSharp.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.CSharp.dll-FB9F4F524F97F3FD786C77AB9FEA2023EFD8F841",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "befd11a78ad7c6e7079320cdbc0eabe1a86617594c2e82cef79469b10da9a34f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "fb9f4f524f97f3fd786c77ab9fea2023efd8f841"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Configuration.CommandLine.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Configuration.CommandLine.dll-D47BB9DBBD1339A14D89FA3D292A418F9F7FFDA6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "6143bad6c66e59e22cd25376e4f23ba0dc690b290a682b9d0620f65eb6870690"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d47bb9dbbd1339a14d89fa3d292a418f9f7ffda6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Configuration.Xml.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Configuration.Xml.dll-2CAC20EA3246162633921AE045680DF0A146F6D3",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e33ce8f63dd02648478f35b57d757f5d539f487d05a82b0c1fd7bb36704d74d4"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "2cac20ea3246162633921ae045680df0a146f6d3"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.FileProviders.Composite.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.FileProviders.Composite.dll-B51C53F0837E04F77788D74BC14E406E10A6D64E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "151d129c27bda1e9d099e4e21d7215518f4a2e443a1db96250068f9a4dc38126"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b51c53f0837e04f77788d74bc14e406e10a6d64e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Identity.Stores.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Identity.Stores.dll-56F040090741C97EB66EE668A9C77CCEEEC89661",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a882deb83a919f6870bc0b7c01a502a8697cbf4d13ba3804d68d614ed718cee3"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "56f040090741c97eb66ee668a9c77cceeec89661"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Logging.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Logging.dll-0D431A65AF114215772B4ACFDD5A95C1BB3B89DA",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1a8ff28cbaabafb7f9dc6df33c2338118149edad1a01da20adb089938f68c46a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "0d431a65af114215772b4acfdd5a95c1bb3b89da"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Primitives.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Primitives.dll-1AACC5337B90D243BD26A646BCB810AC5FF6B2A2",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "2c7135c7cc1ba7b0929b39f2a4b02b4ec5ab6dcb77d62f03f3ce37f269286529"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "1aacc5337b90d243bd26a646bcb810ac5ff6b2a2"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.IdentityModel.Protocols.OpenIdConnect.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.IdentityModel.Protocols.OpenIdConnect.dll-CDD5AC70A93CD2161B777B1EF287A28257434B8B",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "034f43fec9ca10ff7d29640b2da7dd218850585827edaabd9737fae4af582520"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "cdd5ac70a93cd2161b777b1ef287a28257434b8b"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Security.Utilities.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Security.Utilities.dll-AAE3C761268DFD6235C5474AF0B7DDEB648A9111",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "6b083916e55d06b0340d57a997f23cb190ec4dffb443b0e7e96a55380b82a5fe"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "aae3c761268dfd6235c5474af0b7ddeb648a9111"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Mono.Posix.NETStandard.dll",
                          "SPDXID": "SPDXRef-File--Mono.Posix.NETStandard.dll-58B0E4C61FEFC039C58691E728C73E225F22690D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "be0215d90462adbae5f03d6e5c3a969c9842a866b013df7a395769c5c352fa7e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "58b0e4c61fefc039c58691e728c73e225f22690d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./NCrontab.Signed.dll",
                          "SPDXID": "SPDXRef-File--NCrontab.Signed.dll-9AD88B75C8337CC7CA9D5ECC2B21B5C62EF787D1",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "921ab0eaff8097dd8015c68c9ec53005e0d602fc7b1e4c73a9e86c670ef7dd3c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "9ad88b75c8337cc7ca9d5ecc2b21b5c62ef787d1"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./NuGet.LibraryModel.dll",
                          "SPDXID": "SPDXRef-File--NuGet.LibraryModel.dll-8A512F6C8D119C5F2010A7BEC90453FC3A4759D8",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "8b8c5f312f699048bdb17ea3db4fc8aa938b604b7fe2e2f02b7e619a9df535dc"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8a512f6c8d119c5f2010a7bec90453fc3a4759d8"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Collections.Concurrent.dll",
                          "SPDXID": "SPDXRef-File--System.Collections.Concurrent.dll-34F1080DD190C007236E0341298F20EB6D78E96C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b01cc57d238f6e626ed67d4fbc01ca82fc41d57b214dad30e7be102366c07d43"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "34f1080dd190c007236e0341298f20eb6d78e96c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.ComponentModel.EventBasedAsync.dll",
                          "SPDXID": "SPDXRef-File--System.ComponentModel.EventBasedAsync.dll-E38DF058C91C4B1852E00C7261958009FDBEDA6C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f155e585087a6ba305bab086a256b5bc6bc5fc97ea6130694a25c89799fa3d49"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e38df058c91c4b1852e00c7261958009fdbeda6c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Data.DataSetExtensions.dll",
                          "SPDXID": "SPDXRef-File--System.Data.DataSetExtensions.dll-00385EC65383D15F0AC067E2DE9B70D981968C52",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "720f6a919ca94ed9fd86c72c2be542ce129149816f2fdeda771a364b3ab30861"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "00385ec65383d15f0ac067e2de9b70d981968c52"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Diagnostics.PerformanceCounter.dll",
                          "SPDXID": "SPDXRef-File--System.Diagnostics.PerformanceCounter.dll-9DE0ED2DA7662EB219E5302E8EA687420905AB79",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "53b69dedac9f505ac1007c25891afd3965e82b8c2bfe0578b204f7c9b8d2d57f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "9de0ed2da7662eb219e5302e8ea687420905ab79"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Drawing.Common.dll",
                          "SPDXID": "SPDXRef-File--System.Drawing.Common.dll-C8DA45F6DAF200C2E287FC86D3F81A74950A9A39",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "3f202282699945cf4a8c493a95752e4c25ba4702b17213a66b6cec6164a83ba8"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c8da45f6daf200c2e287fc86d3f81a74950a9a39"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IdentityModel.Tokens.Jwt.dll",
                          "SPDXID": "SPDXRef-File--System.IdentityModel.Tokens.Jwt.dll-81F13AE91DC274B64ABF33DF572B058F3E3A86A7",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "177d4c2d2a5891ef834c46990aa76b81ed7a198f70d78229f7374c0706ba0166"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "81f13ae91dc274b64abf33df572b058f3e3a86a7"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.FileSystem.AccessControl.dll",
                          "SPDXID": "SPDXRef-File--System.IO.FileSystem.AccessControl.dll-F3F322FF1A6CADFEC3C01070B8E62497AEC787E6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "4f8975463f146aff0c0c0ec78bbba7cc1b0094c8bbba2f3134b3f1d399431e30"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "f3f322ff1a6cadfec3c01070b8e62497aec787e6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-fibers-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-fibers-l1-1-0.dll-5B511215EE0E347734FB727FAD6A0A959FF81BF1",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "bb2d740333afaea2a73a163f95fa102d018ccd68def28b6815a2be0696ab57db"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "5b511215ee0e347734fb727fad6a0a959ff81bf1"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-localization-l1-2-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-localization-l1-2-0.dll-99C32595F3EDC2C58BDB138C3384194831E901D6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e9539fce90ad8be582b25ab2d5645772c2a5fb195e602ecdbf12b980656e436a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "99c32595f3edc2c58bdb138c3384194831e901d6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-string-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-string-l1-1-0.dll-0CFC5659B23A35C987B96CABBC0D10325316385D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "285a481d7ba9859cc28bededd8f05a90bd648a34d66b8c797118920b40e15e4e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "0cfc5659b23a35c987b96cabbc0d10325316385d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-crt-environment-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-crt-environment-l1-1-0.dll-9E48D096C2E81A7D979F3C6B94315671157206A1",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "00f84c438aab40500a2f2df22c7a4ec147a50509c8d0cdac6a83e4269e387478"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "9e48d096c2e81a7d979f3c6b94315671157206a1"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-crt-runtime-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-crt-runtime-l1-1-0.dll-A704FD91E3C67108B1F02FD5E9F1223C7154A9CC",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "315ded39d9e157cec05d83711c09858c23602857c9d8c88beef121c24c43be84"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a704fd91e3c67108b1f02fd5e9f1223c7154a9cc"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Azure.Identity.dll",
                          "SPDXID": "SPDXRef-File--Azure.Identity.dll-DDC345C2C5E64815F1A105A18850D0A8AFBD5223",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e5787db980104b68a57f66785985f8e947cf42170608e306a6396e185d7e921a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ddc345c2c5e64815f1a105a18850d0a8afbd5223"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./createdump.exe",
                          "SPDXID": "SPDXRef-File--createdump.exe-CE3AD3DAF096E89487493B68D14D4E4D77AACFC6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f5785f7d354173ef61b1264538433c34b02459227337ef6aff863787baf5fa6c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ce3ad3daf096e89487493b68d14d4e4d77aacfc6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./func.dll.config",
                          "SPDXID": "SPDXRef-File--func.dll.config-C5ABD38AA29133E5985ECE8EBBAF525AC5D706AA",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "3d19958ee8ef852d06aaefd3b4daf1d9cab7ec11e3797f95207572d57b984982"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c5abd38aa29133e5985ece8ebbaf525ac5d706aa"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Grpc.Core.Api.dll",
                          "SPDXID": "SPDXRef-File--Grpc.Core.Api.dll-C9259C7B9815C7DE4DE90C3805A6513237F7629A",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "6ee4c3827a4c53aff5b8739bef0823cc13b81d276e162afb64bf4b74dd9a3dce"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c9259c7b9815c7de4de90c3805a6513237f7629a"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AI.DependencyCollector.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AI.DependencyCollector.dll-CD8EA2D06C573D5BA991D01FFFCA40F83929F5E6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "0dec05d1c6823e47e848da26bbe6619150a9eccdc576e138e2d67ea0d5deffb5"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "cd8ea2d06c573d5ba991d01fffca40f83929f5e6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Antiforgery.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Antiforgery.dll-7C5411EB5B6363BDB0408AB46C90C07296154DA8",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "bcf67be656b942bab9236d33a7f66b0150c3ca282a04c7a98092a7492eb9797e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "7c5411eb5b6363bdb0408ab46c90c07296154da8"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Authorization.Policy.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Authorization.Policy.dll-C522326B0F239B293B76CD1785E8FA6DF68BA20B",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d94c42933c0494c2a5eef1169f602ffe23d6b0706cac518756158278f0255076"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c522326b0f239b293b76cd1785e8fa6df68ba20b"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Cors.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Cors.dll-C5B9C2952A7A40AA11DB1BC8A6296BE68C9EAE84",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f29b3191abf42eefaf0e43e746e7004481421a25ca97fc2d972fcded19b44c94"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c5b9c2952a7a40aa11db1bc8a6296be68c9eae84"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Diagnostics.HealthChecks.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Diagnostics.HealthChecks.dll-DFE94FEE6A0211992812FB7ED97F06501CE15F08",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "4ec3192828a43397c6d5179468371c18e71e5e47fc0561e3a4b6ed1cae904ebf"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "dfe94fee6a0211992812fb7ed97f06501ce15f08"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Http.Connections.Common.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Http.Connections.Common.dll-336C30DD804262A43A16BDE3E259D0EBAA65CD17",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "2e89b76e24937e0cb8b785f9679cc6e051a4c0fbadb17fccb50a9710c076bb2f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "336c30dd804262a43a16bde3e259d0ebaa65cd17"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.HttpsPolicy.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.HttpsPolicy.dll-E2DAD0590100DEFA2188E054DEB6D1C865A1B095",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "7b07aef6269ec2cde6d3e1b77f48c3d7fb7f38de58353f5759a98d44a6cf1268"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e2dad0590100defa2188e054deb6d1c865a1b095"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Mvc.Core.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Mvc.Core.dll-BD23332F954EB1490AF703D11C5BBFF1080FBF08",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "4cc08c3b5cefabf9e2cfe65426290da1e25a907aa3ce97d8e9baf721a711bdb2"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "bd23332f954eb1490af703d11c5bbff1080fbf08"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Mvc.Razor.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Mvc.Razor.dll-30E1AE8B7D5C347C25DAF055342DCA3E24747273",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "acb9ffe9024601962b442a44717e240ecb910a0865b9467cd97a0741a33789ba"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "30e1ae8b7d5c347c25daf055342dca3e24747273"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Razor.Runtime.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Razor.Runtime.dll-87D5346820D66E956B6E798B0C26C00AD2C1B0A1",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "44a930d28126cba79af6d159eb6bd1f77a1f0dbd7d4d71b6cfd59fe7aed717e8"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "87d5346820d66e956b6e798b0c26c00ad2c1b0a1"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Server.IIS.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Server.IIS.dll-16582E69E0702ED07F5E136F931DB2B9E4CF20F0",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "46f7a1614bb38f30bc7994d01f025e33aa33d1dfb89c11135f31150ca745a9e7"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "16582e69e0702ed07f5e136f931db2b9e4cf20f0"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.SignalR.Core.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.SignalR.Core.dll-866545F779138D816C1A37E9E90C4785B3951A07",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "35c6c5ed1ede7a53f3dee10b7c007a3aa664d0e93ff62d02ff2e786efcd3c383"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "866545f779138d816c1a37e9e90c4785b3951a07"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.AppService.Middleware.Modules.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.AppService.Middleware.Modules.dll-E62F6BA971D1D424464504838DE5F00D240741C0",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "fd3e1e410429101e63c44c48539314d0bfd57e190a4fa857657a793444e6cc81"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e62f6ba971d1d424464504838de5f00d240741c0"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.Storage.Common.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.Storage.Common.dll-DA77F370D662453FEB7F0E8DFF2CAB3E054B19E1",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "7b24abdff8055aa6afe41308c8538ccf8008e0cf121e72230a6ffc7b579c8acd"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "da77f370d662453feb7f0e8dff2cab3e054b19e1"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.WebJobs.Logging.ApplicationInsights.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.WebJobs.Logging.ApplicationInsights.dll-B02495532565CB88059DCA0C6723FE62CAB4D747",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "02aae1a8b1be0b355ca76a651c98593c52fcdec80a6de45c4d1963d7833cb41e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b02495532565cb88059dca0c6723fe62cab4d747"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Build.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Build.dll-289195B3C1A2189F6A2002DFC62D2DA110030EE1",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "119e25ff5dff9ea684dbb26b3d5d379f1c6a63df6f762e896f676a0eb211b689"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "289195b3c1a2189f6a2002dfc62d2da110030ee1"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.DiaSymReader.Native.amd64.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.DiaSymReader.Native.amd64.dll-EC3CA8F8D3CD2F68F676AD831F3F736D9C64895C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "76d0da51c2ed6ce4de34f0f703af564cbefd54766572a36b5a45494a88479e0b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ec3ca8f8d3cd2f68f676ad831f3f736d9c64895c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Configuration.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Configuration.dll-8DA2D2DC6B4A3429BAB296D0C72321900BB62394",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "750e02875cf8e5242d190b3f80ae64626f32f9619218dc10740f385df390a251"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8da2d2dc6b4a3429bab296d0c72321900bb62394"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.DependencyInjection.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.DependencyInjection.Abstractions.dll-CC1F7C1E74A440A7B577730A094B047786772839",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "71a7c4cc19cbae063cb9fe2427fac901dfc036f266ac1ad0aeea1b1d59e99f5e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "cc1f7c1e74a440a7b577730a094b047786772839"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.FileProviders.Embedded.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.FileProviders.Embedded.dll-5F386826EEFD55282E4F946A6F21D53E779F4DC8",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "32791ae98d9f3480faf48491856f6cd2b7534ecba8dc8de45c8e7d104cf25c35"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "5f386826eefd55282e4f946a6f21d53e779f4dc8"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Localization.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Localization.Abstractions.dll-782FCEC9706CD5FEB61F84DF13B5FF51B136A202",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "50667100f238e8be125d50d6c370b3cf715a4c7001b638dd984f9d38f556aeef"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "782fcec9706cd5feb61f84df13b5ff51b136a202"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Logging.EventLog.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Logging.EventLog.dll-8AAD413C1DE6096827EDD7EEB8A4E6E30E8B0A38",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f604c34e83fe17f6d231e98cbec6e00a7acc55f015f0ba5f1ac859766d2773d3"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8aad413c1de6096827edd7eeb8a4e6e30e8b0a38"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.WebEncoders.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.WebEncoders.dll-CC1568453E20423C9C5CA5579E1170B36AFA2EAA",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "457558fb188a1a5cf2748c7ee9728f964b3d90e47f164b594d84db8f29c8c537"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "cc1568453e20423c9c5ca5579e1170b36afa2eaa"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.IdentityModel.Tokens.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.IdentityModel.Tokens.dll-645A8059A8308C167195C4D6E8211E72D2FD7CC5",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "929dd15f4a58930f21ec9eb95600775348ee63a059f6547a748607ede7521a4c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "645a8059a8308c167195c4d6e8211e72d2fd7cc5"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Spatial.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Spatial.dll-6724E7786C4AC698A01CC981B94CB50F78472DC3",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "df1bf09898ecb028dfa5dfcaefe8ca4d75f3c57c8a98c1eeffe4b9b71a49436e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6724e7786c4ac698a01cc981b94cb50f78472dc3"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./MonoPosixHelper.dll",
                          "SPDXID": "SPDXRef-File--MonoPosixHelper.dll-5FFC52328FE7551CA778AB4329A09EA9FC2288F7",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a57141b26d6ea3326b165bdcb15ca2bcd34737370f52358e12ffc8df41b92c62"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "5ffc52328fe7551ca778ab4329a09ea9fc2288f7"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./netstandard.dll",
                          "SPDXID": "SPDXRef-File--netstandard.dll-366E77DD0F8406CB274A866355D8394E606FBDFD",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f8ced5d01ea372e58fefff1dd84708156579cf1f122bb7ecf1b52c083b497bb2"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "366e77dd0f8406cb274a866355d8394e606fbdfd"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./NuGet.Packaging.dll",
                          "SPDXID": "SPDXRef-File--NuGet.Packaging.dll-CBB0A96551044278C7AFD531E5394526EA729493",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d2dc72f2eb9fc6ce775482a1da300f9a5a547a75cbd082c9a927e30369ede0f6"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "cbb0a96551044278c7afd531e5394526ea729493"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Collections.dll",
                          "SPDXID": "SPDXRef-File--System.Collections.dll-06B387412BE9284C85884E0943A4F9BECAF9E9EE",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "4558e2a23f38653e0dcf0b80c36bd01f29dbf5b04041e045f4b9e6f19c3bb7aa"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "06b387412be9284c85884e0943a4f9becaf9e9ee"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.ComponentModel.Primitives.dll",
                          "SPDXID": "SPDXRef-File--System.ComponentModel.Primitives.dll-7367C35A57C0E04F05F8BBF1F21B3A00F2894F81",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9aa9c9f49946bf0e85d14f136a31ae3e29f425cbff875b32589a68f86a14643b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "7367c35a57c0e04f05f8bbf1f21b3a00f2894f81"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Data.dll",
                          "SPDXID": "SPDXRef-File--System.Data.dll-7AAD9493BEB62FF51D614A70EC5ED66576E20C03",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "8773dbdee5ec433fb88c3b3e500e2691b81b04990a5be8c1a9037f903db9d4ea"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "7aad9493beb62ff51d614a70ec5ed66576e20c03"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Diagnostics.Process.dll",
                          "SPDXID": "SPDXRef-File--System.Diagnostics.Process.dll-75E8322E044EFB6875C5794B1CD03F01266FCE80",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9fd00222eff7ba7fdb7207cf0403f15ef162d9ff4a9733871b3afef91903d1aa"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "75e8322e044efb6875c5794b1cd03f01266fce80"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Drawing.dll",
                          "SPDXID": "SPDXRef-File--System.Drawing.dll-A17B939716C9D28916F9063492EF8F8AF7C09025",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "5cf4c18c1a8fa10ac60c3ed7f2947dbdb52230160622acad0d23c7d1285b8e46"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a17b939716c9d28916f9063492ef8f8af7c09025"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--System.IO.Abstractions.dll-17201E419E7FF36DA62213AE03F69A6815B273F6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "92138da84de978365e54e089ae2470aefcca1270098b3f37b926888c0d3af5c3"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "17201e419e7ff36da62213ae03f69a6815b273f6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.FileSystem.dll",
                          "SPDXID": "SPDXRef-File--System.IO.FileSystem.dll-D348BBCF7FF625E2974D862E55D70A7ABFC611C7",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "3d20f4532156264e194c8b5f180a9dd27625ba5f47e3999fa210d9270ec1ef76"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d348bbcf7ff625e2974d862e55d70a7abfc611c7"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.Pipes.AccessControl.dll",
                          "SPDXID": "SPDXRef-File--System.IO.Pipes.AccessControl.dll-BA0CB82771C62F6CC7BA419CB57247816086395D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ad9addf9470855f2fd90987610b7a83a945482e24d184e5e80cd51307714f99e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ba0cb82771c62f6cc7ba419cb57247816086395d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Memory.dll",
                          "SPDXID": "SPDXRef-File--System.Memory.dll-269A69E0C3181F5AE641B5BFC711F281D7A1996C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "4e5fcb09d65e210065f4d820f99f3606d07918acf24035b68c63fa4507a77641"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "269a69e0c3181f5ae641b5bfc711f281d7a1996c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.NetworkInformation.dll",
                          "SPDXID": "SPDXRef-File--System.Net.NetworkInformation.dll-6068955ED0B20726D1040CC688AF34607715FFB2",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "374f72094157463ee359f34b351c35c9b4c0ff6c0846a25b07be462d93df6f8f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6068955ed0b20726d1040cc688af34607715ffb2"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.WebClient.dll",
                          "SPDXID": "SPDXRef-File--System.Net.WebClient.dll-904E19DDC1A8488722E1D031DF0AF36205AE0159",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ae3cb888473fbd6cd70359e9ef2ca7c0e6243c5581d47a5f6de2129091e7e621"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "904e19ddc1a8488722e1d031df0af36205ae0159"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-file-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-file-l1-1-0.dll-F2A6740BA149A83E4E58E1E331429FA3EB44FBA0",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f353b6c2df7aadb457263a02bce59c44bbab55f98ae6509674cfbc3751f761b9"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "f2a6740ba149a83e4e58e1e331429fa3eb44fba0"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-memory-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-memory-l1-1-0.dll-9B2D0080EDA4BA86A69B2C797D2AFC26B500B2D3",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ef77b3e4fdff944f92908b6feb9256a902588f0cf1c19eb9bf063bb6542abfff"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "9b2d0080eda4ba86a69b2c797d2afc26b500b2d3"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-core-synch-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-core-synch-l1-1-0.dll-645823B0332ADDABA5E4EF40D421B2DA432FDA5E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e050e1bfbb75a278412380c912266225c3dee15031468dae2f6b77ff0617aa91"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "645823b0332addaba5e4ef40d421b2da432fda5e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-crt-filesystem-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-crt-filesystem-l1-1-0.dll-C9D36103BE794A802957D0A8243B066FA22F2E43",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "30bcf934cbcc9ed72ff364b6e352a70a9e2afa46eceadea5c47183cb46cfd16e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c9d36103be794a802957d0a8243b066fa22f2e43"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./api-ms-win-crt-stdio-l1-1-0.dll",
                          "SPDXID": "SPDXRef-File--api-ms-win-crt-stdio-l1-1-0.dll-59753556F471C5BF1DFEF46806CB02CF87590C5C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "3b59a50457f6b6eaa6d35e42722d4562e88bcd716bae113be1271ead0feb7af3"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "59753556f471c5bf1dfef46806cb02cf87590c5c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Azure.Security.KeyVault.Secrets.dll",
                          "SPDXID": "SPDXRef-File--Azure.Security.KeyVault.Secrets.dll-B0FCC112C18E8127CE88394C1171FE24B96DB7B9",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "479d519aa5194441c74de96e60b8895510e0a1ce0998afc98af439d9ae384de6"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b0fcc112c18e8127ce88394c1171fe24b96db7b9"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./dbgshim.dll",
                          "SPDXID": "SPDXRef-File--dbgshim.dll-C2C870F1817189141C0D16C9DE8EE2C7C364633E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f96ea153b7f82a6c581800ec59d9a57e150d6643cb35110309a544a168f37a7e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c2c870f1817189141c0d16c9de8ee2c7c364633e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./func.exe",
                          "SPDXID": "SPDXRef-File--func.exe-762099EAB389378FC78308ADD5EDC4EB55F58805",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a35376f9ea8c72eb14e3f456e4cb8bcc5c432a047aac55f46e6e46bab0f60145"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "762099eab389378fc78308add5edc4eb55f58805"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.Pipelines.dll",
                          "SPDXID": "SPDXRef-File--System.IO.Pipelines.dll-35BD4C4B74D9FC3401A5C9CA256614968314762E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "8249a0dff1f22b11b452b3201f54805bd805bb427479bd8977dcfc04bd87efa2"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "35bd4c4b74d9fc3401a5c9ca256614968314762e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Memory.Data.dll",
                          "SPDXID": "SPDXRef-File--System.Memory.Data.dll-899F9273DA7D9CB76D2F86C1FAB545981EC1C97E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "293ca5d86358fb2ce00da02c63eefcb344689fc0c636b61c97c3f1b15a80aa51"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "899f9273da7d9cb76d2f86c1fab545981ec1c97e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.NameResolution.dll",
                          "SPDXID": "SPDXRef-File--System.Net.NameResolution.dll-8396FC3F9035CB785228A6AFF21097787003FF36",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "7a2a088a6ade7d72ee69edb683769805a9913d807d4ff7e5f822f8702087ae8b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8396fc3f9035cb785228a6aff21097787003ff36"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Grpc.Net.Client.dll",
                          "SPDXID": "SPDXRef-File--Grpc.Net.Client.dll-D0657A8142947A50C26C61E30E05BBCE009A42E2",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1f3486a1ead32587de8300e7736d90dbd9d349db1d47c04ef5fc601b75e3c02c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d0657a8142947a50c26c61e30e05bbce009a42e2"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AI.EventCounterCollector.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AI.EventCounterCollector.dll-6DEE4D90E66589C7E0E9BCF90941132C74349990",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "c147113b4f382c5b60efd6d2f7485c14238237ef1f8ac775214a4feb38ead781"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6dee4d90e66589c7e0e9bcf90941132c74349990"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./es/Microsoft.CodeAnalysis.CSharp.resources.dll",
                          "SPDXID": "SPDXRef-File--es-Microsoft.CodeAnalysis.CSharp.resources.dll-CF8F3374DA1E78ED9B0BE39533F616C5046AE09B",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "15c519ff04056592124f6cc43de618d5cd5e58dd8efcc6ed70a782742d59f228"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "cf8f3374da1e78ed9b0be39533f616c5046ae09b"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Authentication.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Authentication.Abstractions.dll-5934B1D00B3559C4AD8E28937F5847292F02F32E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "94d2d55f8c91e435e8de05af38603461b52935b1676885732ffb231432b7d64c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "5934b1d00b3559c4ad8e28937f5847292f02f32e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Components.Authorization.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Components.Authorization.dll-2CFF0E0E1BBBE0266ED268C3A3BD678F3F8134A0",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "48d841bb092563499dee285de0078ecda888f0ca7e23a56aef631ca1bf077e61"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "2cff0e0e1bbbe0266ed268c3a3bd678f3f8134a0"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Cryptography.Internal.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Cryptography.Internal.dll-CCE6942B4DB54A25B9144A0DD1A816FE67E151AA",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ed32f1ed6f808710adc5d269ce7b5b808440c7ea40a4ac305e47923468dbb88f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "cce6942b4db54a25b9144a0dd1a816fe67e151aa"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.Sockets.dll",
                          "SPDXID": "SPDXRef-File--System.Net.Sockets.dll-6F06E531A48024AFC84080E0CC1AC05ACB2809C7",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "246bfa0e7daffd8208338fcb80ff896eb68ac9d5bbab402f4983b30d44d6cf1a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6f06e531a48024afc84080e0cc1ac05acb2809c7"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.ObjectModel.dll",
                          "SPDXID": "SPDXRef-File--System.ObjectModel.dll-8DD2AC179673E7B9D898847F6F7EFF42ECE74D31",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "dc3e18c841265cf259d344e71692bf40abaeeb47684ce3bd0054777ae188d163"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8dd2ac179673e7b9d898847f6f7eff42ece74d31"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Reactive.Linq.dll",
                          "SPDXID": "SPDXRef-File--System.Reactive.Linq.dll-91A43D0979C1BB06AA3998AF2585EA70E1B46FB8",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d611dc7d933a63363ee9ff4a38d267adbe132067b3832d6195053428b6ffdd79"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "91a43d0979c1bb06aa3998af2585ea70e1b46fb8"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Reflection.Primitives.dll",
                          "SPDXID": "SPDXRef-File--System.Reflection.Primitives.dll-5A7599D558E10AA7842C9EB917867E87CCE37017",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1a460ba2600edbae85114ca011d319798e0d629443ba67711c10c2c92fd3689b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "5a7599d558e10aa7842c9eb917867e87cce37017"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.dll-742695935C3080430F14293E15DF32780E20B27E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "2773c7ae8e1ed3a1dd2b869d004177c9ecbf2b98cc8d129144859c75a66bc4d8"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "742695935c3080430f14293e15df32780e20b27e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Runtime.Extensions.dll",
                          "SPDXID": "SPDXRef-File--System.Runtime.Extensions.dll-FD45D551CAE0D6BBFD74A9D9C9651B38424CB366",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "967aacf1b34347aa613b75c205546bfc558c67e31942284c308de235b3d6cd59"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "fd45d551cae0d6bbfd74a9d9c9651b38424cb366"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./it/Microsoft.CodeAnalysis.CSharp.resources.dll",
                          "SPDXID": "SPDXRef-File--it-Microsoft.CodeAnalysis.CSharp.resources.dll-0596D95674C26DF0A67812905AD1EF4DB17D005A",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "8b4686038c54f5831af7cb237af38475701b8b174b0af367bcdb189a286d2494"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "0596d95674c26df0a67812905ad1ef4db17d005a"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Runtime.Serialization.Formatters.dll",
                          "SPDXID": "SPDXRef-File--System.Runtime.Serialization.Formatters.dll-DD32242BB9CC64E9A8C997BA13ECA6B9481DE5C3",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e218c5ec5fcc5e50ac6b8976e211e42e323dcadf6d4126d4f8c0ac7e21a28229"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "dd32242bb9cc64e9a8c997ba13eca6b9481de5c3"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Http.Connections.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Http.Connections.dll-275E07BBDFFC23CC1ED241D1FFF939952B13D084",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "aed385b7beae7092fbfa5b612b5b5fd5efb70dd5c37297fa10cfec3a83780584"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "275e07bbdffc23cc1ed241d1fff939952b13d084"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Security.Cryptography.Csp.dll",
                          "SPDXID": "SPDXRef-File--System.Security.Cryptography.Csp.dll-C588BA6023DC4195431A4767F022FFE39E1216FB",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "256612589e7c44b14481b2343f61db529230147c89767062ae6cd19c064b9b04"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c588ba6023dc4195431a4767f022ffe39e1216fb"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Security.dll",
                          "SPDXID": "SPDXRef-File--System.Security.dll-73EE68DBD74CD2B1B89A79226D7F9589DB27F21C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "2d7fbbf14ce7d0beeebaf1b45039f2678faeb24ac301a978cdbf0c82d51c7a36"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "73ee68dbd74cd2b1b89a79226d7f9589db27f21c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Text.Encoding.dll",
                          "SPDXID": "SPDXRef-File--System.Text.Encoding.dll-06439408345D3873722FE2FD501418D8FAE4FBEF",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "86351d9ba87d1ece3fa23c32efdadb87ce93eafe089a9e3ea371110b3e4ae8cc"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "06439408345d3873722fe2fd501418d8fae4fbef"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./ko/Microsoft.CodeAnalysis.CSharp.resources.dll",
                          "SPDXID": "SPDXRef-File--ko-Microsoft.CodeAnalysis.CSharp.resources.dll-B71C9BE7123A948EFA73D501EB224E0EB9E7440B",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "da557935a884006fef6d3e26419c7399497622e0b2ab54e83e02739340baee92"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b71c9be7123a948efa73d501eb224e0eb9e7440b"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Identity.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Identity.dll-454B2C74FB887D329E217B7BFAC2CC3021757648",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d3b70cda3c5a886fee27f030ca003ca2c6e6ad19c843cd69e3aa35ea33dcc096"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "454b2c74fb887d329e217b7bfac2cc3021757648"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Mvc.Cors.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Mvc.Cors.dll-46F2DBBD9E6201FC93341DEB43709A42384C40E3",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e5ed1a53f6dee840910ccdd31c7bbe70612fb4c5d609c8b96e5b0cf8eac64c54"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "46f2dbbd9e6201fc93341deb43709a42384c40e3"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Threading.Tasks.Dataflow.dll",
                          "SPDXID": "SPDXRef-File--System.Threading.Tasks.Dataflow.dll-80A981046ABFF0108DF25D663A20B9487929F200",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "7577b305da01e1be0349407f59d7d26adcf4d0e67b9d1d57e4953529e1c6e022"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "80a981046abff0108df25d663a20b9487929f200"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Mvc.Razor.Extensions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Mvc.Razor.Extensions.dll-0447239E10E80976E2BD91FE6D5B422BFA9E0795",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1d04be44fee502af88afa34d98c21ddf9145d62bca8a9a3e069156e9cc84c711"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "0447239e10e80976e2bd91fe6d5b422bfa9e0795"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.ResponseCaching.Abstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.ResponseCaching.Abstractions.dll-5FD900198958745885B0217D917B1F963E0BB86C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "4693dc5b12ca96d910d1a21e69e2d432f2edb3a07889c4d623cf7a7f562f2990"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "5fd900198958745885b0217d917b1f963e0bb86c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./pt-BR/Microsoft.CodeAnalysis.CSharp.resources.dll",
                          "SPDXID": "SPDXRef-File--pt-BR-Microsoft.CodeAnalysis.CSharp.resources.dll-9B8AA02CD09AD270BDCCFDA1CDDB21E116552F6D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "da302d580be93cf44eb1e2e0ec1998115a30a17a366c923df3324d2a2a3abf1a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "9b8aa02cd09ad270bdccfda1cddb21e116552f6d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.Server.IISIntegration.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.Server.IISIntegration.dll-C4E8B44521127338A24C5C9E6EA93AC3450536F8",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9b30e3a687965415483d73922040d00f5abe6d3f708bc0b64810ae4e95a75720"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c4e8b44521127338a24c5c9e6ea93ac3450536f8"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.AspNetCore.SignalR.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.AspNetCore.SignalR.dll-3EB5F00C88720949DC835583363DC2B4809A4F1D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e99348e28db41ba482eb4a23dd8cc1e685425df4be10f8725d627ca549f2baae"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3eb5f00c88720949dc835583363dc2b4809a4f1d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.AppService.Middleware.NetCore.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.AppService.Middleware.NetCore.dll-E0D86083C24B90E39E322BEE01FFEB87A77FBEAD",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9420d22df577c978be8fe4ece613c66226cea3337d40dbd13009bf8beb9ce989"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e0d86083c24b90e39e322bee01ffeb87a77fbead"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Transactions.Local.dll",
                          "SPDXID": "SPDXRef-File--System.Transactions.Local.dll-8C25AA55E045A89EF1812CA52A7571C5A43D9AB0",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "726d355b9d15d02073a4dd7ddf675ae611cfe6e55af8cf0794ade22352206a90"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8c25aa55e045a89ef1812ca52a7571c5a43d9ab0"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Xml.ReaderWriter.dll",
                          "SPDXID": "SPDXRef-File--System.Xml.ReaderWriter.dll-6FF18EF0A2797487E3E41CB1F0F0E01DC09C4A96",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "857815c3cab1e8aba25f6d9f7267408e32fafcaec41a48e2339dbb58c2bbb39d"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6ff18ef0a2797487e3e41cb1f0f0e01dc09c4a96"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./WindowsBase.dll",
                          "SPDXID": "SPDXRef-File--WindowsBase.dll-70F1DD54523E4844D189283DB75492C8217128F3",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "533b649eb94e72f317b175d229924902a23f94de0ef578c123ef58b3c4831bb0"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "70f1dd54523e4844d189283db75492c8217128f3"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./de/Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--de-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-CFEE243159E8ACFFAFBE05A1C05C29F0A94C8865",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "41a538132e956628bc6ff38304d99cc6811e25bbbc419e74db35cc85638c0033"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "cfee243159e8acffafbe05a1c05c29f0a94c8865"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./fr/Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--fr-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-7DB8AE52840C164333D6473D60648E233465D3FA",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "711cf37d8b73c6ec620cf59dc0c390269826d38ca3555dc2d1ad5882dd13992f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "7db8ae52840c164333d6473d60648e233465d3fa"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./ja/Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--ja-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-BAEFFB6D31C439DB9B438C169F6E8A9C22DA1DFD",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "598698e013c9dde65a7debba2903cfea4dc2333b3602ad23aa2494ce450f52d5"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "baeffb6d31c439db9b438c169f6e8a9c22da1dfd"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./pl/Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--pl-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-ED2A1799889941E67E6D43E4F196DE1EC0FC1153",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "add8e3445f466879a3acef0acd9d0c9105354c632a710e6476378c7e6709f0ed"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ed2a1799889941e67e6d43e4f196de1ec0fc1153"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./ru/Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--ru-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-D3E0CC6565AF0619ED7C6994FF6AC44606BD9EB7",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "cdedff372b63286c93dcbc047e919dc33d1045e010ca66e78387d5adc0d5d022"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d3e0cc6565af0619ed7c6994ff6ac44606bd9eb7"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/__main__.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp---main--.py-291CE257944E1268C117AF0A0E154D28C5BA6F8C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "3770086d9b82630f45acbf11db2933c4aef60665d36b826b0862eba306df67a7"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "291ce257944e1268c117af0a0e154d28c5ba6f8c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/resources.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib-resources.py-C0A1E73FBAACB48DD606B30CA01EE4E3621C9394",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d851afd191c5d782978cb2252f447df7597241019c7b0392e2627ee67f895677"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c0a1e73fbaacb48dd606b30ca01ee4e3621c9394"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/wheel.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib-wheel.py-01886EC499A3A93938EC590DC757A2D46BE33610",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "6d1b51e5b351feefc3c24c24b4dd5b819bb02d53894f5a7fbcd2143f237c9097"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "01886ec499a3a93938ec590dc757a2d46be33610"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.Storage.File.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.Storage.File.dll-DA7FD190FC1077F83728B022CB71A944F5C83094",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "0c843e4a9483ba235c0175c64206935af88bb44f7e5fbadef3d1ffe11ac01c17"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "da7fd190fc1077f83728b022cb71a944f5c83094"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./templates/itemTemplates.4.0.2848.nupkg",
                          "SPDXID": "SPDXRef-File--templates-itemTemplates.4.0.2848.nupkg-7C0BC55F28A79DC878BF659BA720454E20D8DCC2",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9f5064d26f1acf59a71ea4d8146353ab54ff79cddc18ed05ccda417d99155ea8"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "7c0bc55f28a79dc878bf659ba720454e20d8dcc2"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Azure.WebJobs.Rpc.Core.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Azure.WebJobs.Rpc.Core.dll-6592B7D3B13D8170EE3F472D1B0F6984420F805A",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "66726b240bd61526e03a5408a9ab8d66077602684f6519a189a88dd42551ef13"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6592b7d3b13d8170ee3f472d1b0f6984420f805a"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/index.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib-index.py-DF0AAC19495F85C4DE57F566C009D4A7D9BF97DC",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "4972b3a5008445cb71603329fce2de7b67f42747b5f5984674222832551f5103"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "df0aac19495f85c4de57f566c009d4a7d9bf97dc"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tr/Microsoft.CodeAnalysis.CSharp.resources.dll",
                          "SPDXID": "SPDXRef-File--tr-Microsoft.CodeAnalysis.CSharp.resources.dll-DDDE2609E20E8AD800D037066F995E0C7D3E88CD",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "5127251b0140a88976132fcf18a1c6356eccc5060bb628bbff7d2479cf83efcf"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ddde2609e20e8ad800d037066f995e0c7d3e88cd"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/t64.exe",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib-t64.exe-0CE7E1172989A55D9CC07E204AF0B00B22D2EA7C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a00a877acefcad45953343ad56a22152f7aaba5fcf2a10215d84169d47fbcd1d"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "0ce7e1172989a55d9cc07e204af0b00b22d2ea7c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/_backport/shutil.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib--backport-shutil.py-2E56E046FE49365DBD8AF18FC25824B53F6C4467",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "556d6ddee62a5235991fb8d5fba4228a62e19e5768579b88a47e04ba24f58dfc"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "2e56e046fe49365dbd8af18fc25824b53f6c4467"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tr/Microsoft.CodeAnalysis.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--tr-Microsoft.CodeAnalysis.Scripting.resources.dll-FA6D246A5AA98FDE88779E859C344D1D9187B56A",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "c4728c54efda32a69a1f7cc933153ea83845dbee0f06eee63b52c8a2bebdc862"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "fa6d246a5aa98fde88779e859c344d1d9187b56a"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Build.Framework.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Build.Framework.dll-EFF7D0B308A2F70C97F0B035CB28874FEDA113D2",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a4855c57909778848876f0ab1321319bc9b74dee939ebfd741305c5a8b1ed7d8"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "eff7d0b308a2f70c97f0b035cb28874feda113d2"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./zh-Hant/Microsoft.CodeAnalysis.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--zh-Hant-Microsoft.CodeAnalysis.Scripting.resources.dll-A5E5EB5E4B522536229B73079F33A6A41346FCDD",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a13634259506978a6b1d4d0b1338ab0ebab4ec4494e71a37044e4bdce74e2c41"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a5e5eb5e4b522536229b73079f33a6a41346fcdd"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.DotNet.PlatformAbstractions.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.DotNet.PlatformAbstractions.dll-D63333AFF2861F9FC39F3AB5DE75B7C8D6DD3340",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b9c07d7163691cf99134836c74fcb7ed60e9304a45e180990e8db585a398165e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d63333aff2861f9fc39f3ab5de75b7c8d6dd3340"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./zh-Hant/Microsoft.CodeAnalysis.CSharp.resources.dll",
                          "SPDXID": "SPDXRef-File--zh-Hant-Microsoft.CodeAnalysis.CSharp.resources.dll-894DC335A970B974E5DAE5ECFFDEC4D734086563",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d45972ca9854b538ca2d9507551ef34a2656c6f822553fdca1c94f524ac70642"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "894dc335a970b974e5dae5ecffdec4d734086563"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Configuration.EnvironmentVariables.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Configuration.EnvironmentVariables.dll-3FBECD3B8AECDD582FB6AE977734DDE40054402B",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "7ae9b77d19ae0992572f91d59fa03f6e07f47ffe288dd8de63c9048ec61b19cd"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3fbecd3b8aecdd582fb6ae977734dde40054402b"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.DependencyInjection.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.DependencyInjection.dll-E886B426AF8488308D47B68B101F4FB4DFE5AAA1",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e7a2d6fbe075166bbd8e36ab3c66c91ffc295e38c220ed2276aeb2ff1dd2786a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e886b426af8488308d47b68b101f4fb4dfe5aaa1"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.FileProviders.Physical.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.FileProviders.Physical.dll-561BD6478B3EA3A9D2C5257DD602F70D27D11BC2",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "570eacb9d218e0112d15b8935e1e39501ce30792cc893256285d582157cd9fa9"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "561bd6478b3ea3a9d2c5257dd602f70d27d11bc2"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Localization.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Localization.dll-2488AD4970DFD16DFB575B6707C63F54D56BE637",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "57c03f66364236e3cd88d95412a5c1b39e39c6744d2fddeb3d4eb0f5cc7c12f3"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "2488ad4970dfd16dfb575b6707c63f54d56be637"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Extensions.Logging.EventSource.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Extensions.Logging.EventSource.dll-5F84A15660081A5FA112B4AF7AE37458BA1EB3F0",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "09bbd91349592fa25cfdaca451b761ec28eb5a07f1a857a8ac293dc7e17fd9ce"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "5f84a15660081a5fa112b4af7ae37458ba1eb3f0"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.Identity.Client.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.Identity.Client.dll-C57D83CFF7A263DC64044FFA676AC6182621EE63",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "3b24cbc90ea4812a0eeacd25df4725d3f0266e67b2c76a98f51ed33cd2324959"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c57d83cff7a263dc64044ffa676ac6182621ee63"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.IdentityModel.Validators.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.IdentityModel.Validators.dll-3719D88F7B40B994C76FB141263BBFC5FA863BE2",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f58fc5188617832b54be86f2226b35b23a202473158137b88fa3e898b27b099e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3719d88f7b40b994c76fb141263bbfc5fa863be2"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Private.CoreLib.dll",
                          "SPDXID": "SPDXRef-File--System.Private.CoreLib.dll-9B3BF2E9FA7DC0701FF53EE7A92D0539BB9D5093",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "fafbcdcf9941baef93692aecc5a3cddc05fe8f81ed3fa4e96fe6b70451819bd4"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "9b3bf2e9fa7dc0701ff53ee7a92d0539bb9d5093"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Reflection.DispatchProxy.dll",
                          "SPDXID": "SPDXRef-File--System.Reflection.DispatchProxy.dll-416F565F616AE79F73294416E2C21445E3290C38",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a7c277ab65d3ec547ea3bf60fcb56bd6a1eb3ef00f570d50f424317b306f356c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "416f565f616ae79f73294416e2c21445e3290c38"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Reflection.TypeExtensions.dll",
                          "SPDXID": "SPDXRef-File--System.Reflection.TypeExtensions.dll-78FF8B89263A94CC57EBEF217447CABBC3CF57C0",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "982d4825f04d8a797ac31f9c8f41446bba15e0ae4da7a66d93891b9b86da180b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "78ff8b89263a94cc57ebef217447cabbc3cf57c0"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Runtime.Handles.dll",
                          "SPDXID": "SPDXRef-File--System.Runtime.Handles.dll-9277AEE249A7335FB8538D48724473223C8F4250",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "3910a8306054ac90272d15f141135f6d42c4fd6905857b44bcc0fcac9db88641"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "9277aee249a7335fb8538d48724473223c8f4250"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Runtime.Serialization.Json.dll",
                          "SPDXID": "SPDXRef-File--System.Runtime.Serialization.Json.dll-6DCA07D490ACC18723FB9F841CE7C40EE0FB065C",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "8d402335627f7da96f8b28b8893c92e80bafbb700952dd53097e17888d9d725a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6dca07d490acc18723fb9f841ce7c40ee0fb065c"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Security.Cryptography.Encoding.dll",
                          "SPDXID": "SPDXRef-File--System.Security.Cryptography.Encoding.dll-28E2D2873F68932DC31F423A000EBBDA19303BED",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "7606f5ef5da99d0ca92be06ea869b81e4eb5fc0b8104493ccea5bbb9888b25af"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "28e2d2873f68932dc31f423a000ebbda19303bed"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Security.Permissions.dll",
                          "SPDXID": "SPDXRef-File--System.Security.Permissions.dll-F8EED1FAD4218F32A1251FAC65D42DBED903FC77",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "74ef3b67960a9b569fed9ac457157769dbfe433b0f4fa13c52167c2246bfed71"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "f8eed1fad4218f32a1251fac65d42dbed903fc77"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Text.Encoding.Extensions.dll",
                          "SPDXID": "SPDXRef-File--System.Text.Encoding.Extensions.dll-DEF428287EC14D269097C00BB5F75C39E27CB62F",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "85e8c7afe7eae7f9c994edb32f7a07e5f61cf042bac5bef211a03c621a46656e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "def428287ec14d269097c00bb5f75c39e27cb62f"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Threading.Tasks.dll",
                          "SPDXID": "SPDXRef-File--System.Threading.Tasks.dll-8D6DD83682022BDC2D740F04729E6A143491E8A2",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ca12dde5723cfe0ae590baf6cd0c7ce291439c74ff38f83277a8255800462297"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8d6dd83682022bdc2d740f04729e6a143491e8a2"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.ValueTuple.dll",
                          "SPDXID": "SPDXRef-File--System.ValueTuple.dll-8F5F9BA661457A9AD484C072BB6C3BDD8AE24F8D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "73227742bd24fa7efecf1381fd6e290113cb74740f416699a924d942a214ba35"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8f5f9ba661457a9ad484c072bb6c3bdd8ae24f8d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Xml.Serialization.dll",
                          "SPDXID": "SPDXRef-File--System.Xml.Serialization.dll-71FA7BB0EEE7A777F2FDD2E43EAF884A9DF22A59",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "813e226e883f71259f21d5c63dd240fd8c64fa6e702f47b136b18e2ecd7cce1b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "71fa7bb0eee7a777f2fdd2e43eaf884a9df22a59"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./YamlDotNet.dll",
                          "SPDXID": "SPDXRef-File--YamlDotNet.dll-829C27A6EC45FDB04D83DFBD6FD98D5595E86EAC",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9faed3ce0c34475dc0c040027da4beac52873c9b853c866084583f25417c6f2b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "829c27a6ec45fdb04d83dfbd6fd98d5595e86eac"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./de/Microsoft.CodeAnalysis.resources.dll",
                          "SPDXID": "SPDXRef-File--de-Microsoft.CodeAnalysis.resources.dll-8951D2BC2C4BDBF3C21D55D34E78ED7E1AC85AD1",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "7d14ac8f53df0f032382c67d8c3761409f57a10e2f2ca25375138711fbbdab96"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "8951d2bc2c4bdbf3c21d55d34e78ed7e1ac85ad1"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./fr/Microsoft.CodeAnalysis.resources.dll",
                          "SPDXID": "SPDXRef-File--fr-Microsoft.CodeAnalysis.resources.dll-5DCC502E86D0850BCF69694E3CFA2406445C2B85",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b98f565de6d0018049abe009cc72cd15dc8fec06665dc44d3982528c734be3d6"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "5dcc502e86d0850bcf69694e3cfa2406445c2b85"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./ja/Microsoft.CodeAnalysis.resources.dll",
                          "SPDXID": "SPDXRef-File--ja-Microsoft.CodeAnalysis.resources.dll-6CC78EC90FD50F26B4546469BB6902055D2C9E12",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "25ab99724a65852298783910291b3a75c144a45cd677fd69359c270ba528c87b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6cc78ec90fd50f26b4546469bb6902055d2c9e12"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./pl/Microsoft.CodeAnalysis.resources.dll",
                          "SPDXID": "SPDXRef-File--pl-Microsoft.CodeAnalysis.resources.dll-834EBF2F07FF84816E9E5C74946673BC0BA71D86",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "331095d7c0d4cf44947501fdfa8e0b03c6148d599f4f7b1891a3907f5d38f15e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "834ebf2f07ff84816e9e5c74946673bc0ba71d86"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./ru/Microsoft.CodeAnalysis.resources.dll",
                          "SPDXID": "SPDXRef-File--ru-Microsoft.CodeAnalysis.resources.dll-6B17357C20E6B38578C965AF792539AE2CA0C33E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "b03bbea4e6e9282e6d5f02107023a4c87ae26434b4f593c80eb6fb015b1f1f5a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "6b17357c20e6b38578c965af792539ae2ca0c33e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/compat.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib-compat.py-0F5250CC1C29C5147D901F241354D8A8C06A6DBB",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "c5d3599aa14de47c05df41e3467e4ce35e69702da48174415e7efaef14bcbfe3"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "0f5250cc1c29c5147d901f241354d8a8c06a6dbb"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/scripts.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib-scripts.py-79A05BFDF90FEF490CB8D4F92A4F3F8CFFEA8048",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "380904c3146f2335fe5527e112db5010a24554b038ee06d6d0e8105c946cece4"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "79a05bfdf90fef490cb8d4f92a4f3f8cffea8048"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/__init__.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib---init--.py-BF0C570483CBE9AC173790CEB30ED8127595A11E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "8339758635179831aba91c94ed92e307024601c3229906eb676d973d568a6911"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "bf0c570483cbe9ac173790ceb30ed8127595a11e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tr/Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--tr-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-E85E559518CBA0A8BD535077AE313C2AA8E85937",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "28d2c5792b3794dc5c2c1017fcfd4aa6d3d59b8c394fa8a6c714dd5b0d68c23e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "e85e559518cba0a8bd535077ae313c2aa8e85937"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./zh-Hant/Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--zh-Hant-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-C21E145EAC488594EE6D8C7E2C85EA7E47A0DEE7",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "189bb229b6bb11e76ca4213aa49b38263f5cd32aeb36bb620451ebd670c1553a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c21e145eac488594ee6d8c7e2c85ea7e47a0dee7"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Microsoft.VisualBasic.Core.dll",
                          "SPDXID": "SPDXRef-File--Microsoft.VisualBasic.Core.dll-7C927C00CB74A898CC7DDEF573FAEFD6EE9632C1",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "2218c15fb457522ab326e83fc77914736a9ee04c7af735a2fea5075880e3b4a5"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "7c927c00cb74a898cc7ddef573faefd6ee9632c1"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./mscordaccore.dll",
                          "SPDXID": "SPDXRef-File--mscordaccore.dll-60659D082531F728C16BC3959011CB744802C6BF",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "7130e7294d76b9abc55d45558bbc233921b7a7c2e156f2453451a3b3c60eee9a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "60659d082531f728c16bc3959011cb744802c6bf"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Newtonsoft.Json.Bson.dll",
                          "SPDXID": "SPDXRef-File--Newtonsoft.Json.Bson.dll-0ED43A73F49E0DF7B2FA681A627CAD7E25074165",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "f3c56166d7f90296bbe6b03f64335623c3165ed25948288f1f316fa74dd8327f"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "0ed43a73f49e0df7b2fa681a627cad7e25074165"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./NuGet.ProjectModel.dll",
                          "SPDXID": "SPDXRef-File--NuGet.ProjectModel.dll-7D4E51A053453C3A896A31197ACB1E2151F18A26",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "306c0f9d5cd1d44230df1cd3691c33f569a6d5fd506cb53cc1617bc199b1eef5"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "7d4e51a053453c3a896a31197acb1e2151f18a26"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Collections.Immutable.dll",
                          "SPDXID": "SPDXRef-File--System.Collections.Immutable.dll-A79A4E3F6F16760BC1613B60DD3C1EFC5FAF5608",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "154784195c15f43e7c929cadb930d997ec36324ec58874e4f3a70d9ca22bd3a6"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a79a4e3f6f16760bc1613b60dd3c1efc5faf5608"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.ComponentModel.TypeConverter.dll",
                          "SPDXID": "SPDXRef-File--System.ComponentModel.TypeConverter.dll-A44F2E3050252F03A7A76F60DA6E1EE2737F39DD",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a2433b8a7caa7a95958b8b9c2c14f082d16f16cca0e6afc056424378d851be9e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a44f2e3050252f03a7a76f60da6e1ee2737f39dd"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Diagnostics.Contracts.dll",
                          "SPDXID": "SPDXRef-File--System.Diagnostics.Contracts.dll-B7E1B3426A4C714B2E5720773CD0FBA32BAA088D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d3599bcca1f0ee3c77224c35682fdc51454cf65cdee755a13619aff119a528ba"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b7e1b3426a4c714b2e5720773cd0fba32baa088d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Diagnostics.StackTrace.dll",
                          "SPDXID": "SPDXRef-File--System.Diagnostics.StackTrace.dll-26708A6B8E832C5E9C06076D9811F80F47967EC7",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "0b07bd23390b2476d89603fee3d30da5905208ca0c06f8ac5d388d8c6cce5a53"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "26708a6b8e832c5e9c06076d9811f80f47967ec7"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Drawing.Primitives.dll",
                          "SPDXID": "SPDXRef-File--System.Drawing.Primitives.dll-3BD10E67EEB9B1840B3BDEE0D2DE772E83B8185E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d865454a6f66b7c135718f7714c0c1092c6fc4e0747fdc3625683e62d74a988e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3bd10e67eeb9b1840b3bdee0d2de772e83b8185e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.Compression.Brotli.dll",
                          "SPDXID": "SPDXRef-File--System.IO.Compression.Brotli.dll-28F039A46D292CE935471CFE730FA29248B97438",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "0d69a679921159d3c242c00cb98131dbcb2c3fc6ee644ed7cdfc4fe7c5bad67d"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "28f039a46d292ce935471cfe730fa29248b97438"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.FileSystem.DriveInfo.dll",
                          "SPDXID": "SPDXRef-File--System.IO.FileSystem.DriveInfo.dll-393FDA5B0825E193D222CA93CDEDEEDAA10E3EE0",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "c34f1497d93ba8fedddb6ee41e1496f5a4c2cf62025011702da2755f8993b05e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "393fda5b0825e193d222ca93cdedeedaa10e3ee0"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.IO.Pipes.dll",
                          "SPDXID": "SPDXRef-File--System.IO.Pipes.dll-82A3AB1ACE5563B7B78358FF48F20A471E95A110",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "1cb18f440d00c9bcb50154979572380427ba115d903305d0e7cb5b70c6af716b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "82a3ab1ace5563b7b78358ff48f20a471e95a110"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.dll",
                          "SPDXID": "SPDXRef-File--System.Net.dll-58846944B387B38056D499FAAAE6952B2C8674D8",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "4d0ec8b3ebab4e93f6f1a0fddfc5429cc27593154fa78115fa6c03c828e71242"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "58846944b387b38056d499faaae6952b2c8674d8"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.Ping.dll",
                          "SPDXID": "SPDXRef-File--System.Net.Ping.dll-D684CE72601635A1A2074F28D508723280C3B322",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "0a326994bcaa8f25b2bb0166cb9bfa0f228d076254ae5994f989064f73779035"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "d684ce72601635a1a2074f28d508723280c3b322"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Net.WebHeaderCollection.dll",
                          "SPDXID": "SPDXRef-File--System.Net.WebHeaderCollection.dll-421E35C415F388A86DB86CC8C549CD134FBD00B3",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "c23ed5a50c78b776ebf9afca522489dc5c8eb88c82e0ae575aa3f751eee87b15"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "421e35c415f388a86db86cc8c549cd134fbd00b3"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Private.DataContractSerialization.dll",
                          "SPDXID": "SPDXRef-File--System.Private.DataContractSerialization.dll-5E6C322735F49FA45A2BA1B3C152412BBBB781B1",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "2e1e8a38c01aee15a8a7652e163746fa3c30d790abae0c8fce7e8be8786e4cd3"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "5e6c322735f49fa45a2ba1b3c152412bbbb781b1"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Reflection.dll",
                          "SPDXID": "SPDXRef-File--System.Reflection.dll-37B710DA8CCF485FD80CD175CFA5D847E1920CF6",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "dd62859766de4cbaef85577264e3ccb1f0d75ab9f8613f31e7d785d0dcf10b3a"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "37b710da8ccf485fd80cd175cfa5d847e1920cf6"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Resources.Reader.dll",
                          "SPDXID": "SPDXRef-File--System.Resources.Reader.dll-AA60B1B7BF5219105189A4EADAE1BDCE5566FDBF",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "d3ad2f4b699320f72ce592b6c2068d9371c17bc0f14572fdec07efd9e52c9b55"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "aa60b1b7bf5219105189a4eadae1bdce5566fdbf"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Runtime.InteropServices.dll",
                          "SPDXID": "SPDXRef-File--System.Runtime.InteropServices.dll-3094ABCA65BD4D729AFD09C716CD929F2DD6BDFE",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "cd4072b38ca583eb0428ab35da0b109e3f34e9b5d6e0e4ad1bceec83cd5ee094"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3094abca65bd4d729afd09c716cd929f2dd6bdfe"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Runtime.Serialization.Primitives.dll",
                          "SPDXID": "SPDXRef-File--System.Runtime.Serialization.Primitives.dll-24B1CDA953A0282FABC6A2E203E2478789079B6B",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "21eb5343a3a27ff4b412d816b49a4c5610be2026823d8cb666eedc3806bde85b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "24b1cda953a0282fabc6a2e203e2478789079b6b"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Security.Cryptography.OpenSsl.dll",
                          "SPDXID": "SPDXRef-File--System.Security.Cryptography.OpenSsl.dll-0AC91F1CF0E676EC9D2E4D4FECDB508018146A2E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "68f71684c5bb75b7cb9e5e547da6f821561ae8d5bf716a272fc90e2386425a9e"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "0ac91f1cf0e676ec9d2e4d4fecdb508018146a2e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Security.Principal.dll",
                          "SPDXID": "SPDXRef-File--System.Security.Principal.dll-1D11CD22E07DE96E742A87552E6CEE2AC77EE277",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e75d70fb3a5e5d9760382e600e8e02bc06511a04ba170cde233a50e17529155b"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "1d11cd22e07de96e742a87552e6cee2ac77ee277"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Text.Encodings.Web.dll",
                          "SPDXID": "SPDXRef-File--System.Text.Encodings.Web.dll-4A18B7F40BC37A4F9DBE5B33A502C228E95B3EF8",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "33aeba68f865cf253fa8cf3916dab44fa220ed2d7fe1f60cb8f5a57433fd4eea"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "4a18b7f40bc37a4f9dbe5b33a502c228e95b3ef8"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Threading.Tasks.Extensions.dll",
                          "SPDXID": "SPDXRef-File--System.Threading.Tasks.Extensions.dll-9E327DDF157B8AD495D8A5384619232FFC0FCB41",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "97acfbaff65d9d96753c035fe5d97f809697cdc739ecf7e57d06ad4896c30377"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "9e327ddf157b8ad495d8a5384619232ffc0fcb41"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Web.dll",
                          "SPDXID": "SPDXRef-File--System.Web.dll-53090F9C69E08AAC934A7B7294264322D1D4FFC9",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "8de4141a19e023c7499ae4358d0fb2794242d833b646c4d3b7afc346aa2fcef0"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "53090f9c69e08aac934a7b7294264322d1d4ffc9"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./System.Xml.XDocument.dll",
                          "SPDXID": "SPDXRef-File--System.Xml.XDocument.dll-B232B05546FB6C46B5162B0A81F7F756E18FD0AA",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "3acba149a96e787289a2b0c3df0c792311f111d741e2ea288afbac00f1c46be2"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b232b05546fb6c46b5162b0a81f7f756e18fd0aa"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./Yarp.ReverseProxy.dll",
                          "SPDXID": "SPDXRef-File--Yarp.ReverseProxy.dll-B86D4C114D88C2B271EAA28998E4DF03AB1D2D56",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "349c67d46581d2a97fe008e0b66a33211b4d9597977906a572eb5c21b11d7236"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "b86d4c114d88c2b271eaa28998e4df03ab1d2d56"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./de/Microsoft.CodeAnalysis.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--de-Microsoft.CodeAnalysis.Scripting.resources.dll-3D85452F7E8C3A63C212CA6E9EFB390A9973DDCB",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "ffc1db022e6f921e62477883abb17108b9be522a988f6301501715816ed4cadd"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3d85452f7e8c3a63c212ca6e9efb390a9973ddcb"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./fr/Microsoft.CodeAnalysis.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--fr-Microsoft.CodeAnalysis.Scripting.resources.dll-FDA2FFAE375FD0F5DF67E9B2558FB65E4124D14B",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "73d177490bd91a23446ed5679dd8368c07831c808003bf5e2a6a344872f87b25"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "fda2ffae375fd0f5df67e9b2558fb65e4124d14b"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./ja/Microsoft.CodeAnalysis.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--ja-Microsoft.CodeAnalysis.Scripting.resources.dll-637E58E0DC54D0DB0DFC436C44B912DD7467087D",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "9925935ceb680fbdcf4dc86134eaca1118ff220955ec7c9a629e5e734afab8da"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "637e58e0dc54d0db0dfc436c44b912dd7467087d"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./pl/Microsoft.CodeAnalysis.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--pl-Microsoft.CodeAnalysis.Scripting.resources.dll-3E68F5757837C46794DFB6059B96C360D7524968",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "e526d798065078b8c44079371b3b087b1e1a47d880ec1fd674d56d6d9744c545"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "3e68f5757837c46794dfb6059b96c360d7524968"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./ru/Microsoft.CodeAnalysis.Scripting.resources.dll",
                          "SPDXID": "SPDXRef-File--ru-Microsoft.CodeAnalysis.Scripting.resources.dll-291F75CBBE50F8790AAD0E249EEEC60C2B54CA25",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "36bc27fcf093a7b25a875061e45e65be9223610fd9ca53c760b776d80c7ed497"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "291f75cbbe50f8790aad0e249eeec60c2b54ca25"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/database.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib-database.py-431F3A3DD6A71B4D33F08CD844BF331D306E4952",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "7e1373103b5be075eba712b242f855cc35dc3a2265ceb38cfbe5189ef09e66b2"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "431f3a3dd6a71b4d33f08cd844bf331d306e4952"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/t32.exe",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib-t32.exe-C345479D6DC53A102CCB05259C0C858A1DDD7D8E",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "352df104254095ddf925514d99bfb5411c95b5386e90caf06557979f82e16844"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "c345479d6dc53a102ccb05259c0c858a1ddd7d8e"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tools/python/packapp/distlib/_backport/misc.py",
                          "SPDXID": "SPDXRef-File--tools-python-packapp-distlib--backport-misc.py-984ED95559D8839532093DA0DCCA3BF37F49CA77",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "29679c20d75b14d3b148e3f57c617af340899da0ba4b87c146012d6984f0d228"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "984ed95559d8839532093da0dcca3bf37f49ca77"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./tr/Microsoft.CodeAnalysis.resources.dll",
                          "SPDXID": "SPDXRef-File--tr-Microsoft.CodeAnalysis.resources.dll-CE343ADF483DE76D6D7DA3FAF0FBE25AE358B906",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "a0e04f5172036803c751ac6cc19570a5fd418802580f5237f45f82d3eed866c6"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "ce343adf483de76d6d7da3faf0fbe25ae358b906"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        },
                        {
                          "fileName": "./zh-Hant/Microsoft.CodeAnalysis.resources.dll",
                          "SPDXID": "SPDXRef-File--zh-Hant-Microsoft.CodeAnalysis.resources.dll-A00F986ED3707EAC6031137F7FBD7D72B829E7E2",
                          "checksums": [
                            {
                              "algorithm": "SHA256",
                              "checksumValue": "71acb837d43175bfab007f84b6524f5788157db44ec20d68b7257708f8a6835c"
                            },
                            {
                              "algorithm": "SHA1",
                              "checksumValue": "a00f986ed3707eac6031137f7fbd7d72b829e7e2"
                            }
                          ],
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoInFiles": [
                            "NOASSERTION"
                          ],
                          "copyrightText": "NOASSERTION"
                        }
                      ],
                      "packages": [
                        {
                          "name": "Azure Pipelines Hosted Image win22",
                          "SPDXID": "SPDXRef-Package-DF304070604CA4454758A684C6278D8D98E17652BCC5B38C6DBB62BEA9146E56",
                          "downloadLocation": "NOASSERTION",
                          "filesAnalyzed": false,
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoFromFiles": [
                            "NOASSERTION"
                          ],
                          "licenseDeclared": "NOASSERTION",
                          "copyrightText": "NOASSERTION",
                          "versionInfo": "20240122.1.0",
                          "externalRefs": [
                            {
                              "referenceCategory": "PACKAGE_MANAGER",
                              "referenceType": "purl",
                              "referenceLocator": "https://github.com/actions/virtual-environments"
                            }
                          ],
                          "supplier": "Microsoft/GitHub"
                        },
                        {
                          "name": "Microsoft.Azure.WebJobs.ProjectTemplates",
                          "SPDXID": "SPDXRef-Package-5CC134377D63F2B953900DD3E7C5FB9B61232E2A2DA0CF049D2BE29F41BB6008",
                          "downloadLocation": "NOASSERTION",
                          "filesAnalyzed": false,
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoFromFiles": [
                            "NOASSERTION"
                          ],
                          "licenseDeclared": "NOASSERTION",
                          "copyrightText": "NOASSERTION",
                          "versionInfo": "4.0.2848",
                          "externalRefs": [
                            {
                              "referenceCategory": "PACKAGE_MANAGER",
                              "referenceType": "purl",
                              "referenceLocator": "pkg:nuget/Microsoft.Azure.WebJobs.ProjectTemplates%404.0.2848"
                            }
                          ],
                          "supplier": "Organization: Microsoft"
                        },
                        {
                          "name": "Microsoft.Azure.Functions.Worker.ItemTemplates",
                          "SPDXID": "SPDXRef-Package-42010909C1E3F063A7999907875B04F84C0BB7206D3414D946F6A1DF619AAE7F",
                          "downloadLocation": "NOASSERTION",
                          "filesAnalyzed": false,
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoFromFiles": [
                            "NOASSERTION"
                          ],
                          "licenseDeclared": "NOASSERTION",
                          "copyrightText": "NOASSERTION",
                          "versionInfo": "4.0.2848",
                          "externalRefs": [
                            {
                              "referenceCategory": "PACKAGE_MANAGER",
                              "referenceType": "purl",
                              "referenceLocator": "pkg:nuget/Microsoft.Azure.Functions.Worker.ItemTemplates%404.0.2848"
                            }
                          ],
                          "supplier": "Organization: Microsoft"
                        },
                        {
                          "name": "Microsoft.Azure.WebJobs.ItemTemplates",
                          "SPDXID": "SPDXRef-Package-540F77C766E1C5016121614574A1CC927692671E4F94CCF1D0B37E354969C0EB",
                          "downloadLocation": "NOASSERTION",
                          "filesAnalyzed": false,
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoFromFiles": [
                            "NOASSERTION"
                          ],
                          "licenseDeclared": "NOASSERTION",
                          "copyrightText": "NOASSERTION",
                          "versionInfo": "4.0.2848",
                          "externalRefs": [
                            {
                              "referenceCategory": "PACKAGE_MANAGER",
                              "referenceType": "purl",
                              "referenceLocator": "pkg:nuget/Microsoft.Azure.WebJobs.ItemTemplates%404.0.2848"
                            }
                          ],
                          "supplier": "Organization: Microsoft"
                        },
                        {
                          "name": "Microsoft.Azure.Functions.Worker.ProjectTemplates",
                          "SPDXID": "SPDXRef-Package-C6E55E60695547E7ED26F8E9DBAAFEF6E656CD0B66175AB630624F4E3F7EB4F8",
                          "downloadLocation": "NOASSERTION",
                          "filesAnalyzed": false,
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoFromFiles": [
                            "NOASSERTION"
                          ],
                          "licenseDeclared": "NOASSERTION",
                          "copyrightText": "NOASSERTION",
                          "versionInfo": "4.0.2848",
                          "externalRefs": [
                            {
                              "referenceCategory": "PACKAGE_MANAGER",
                              "referenceType": "purl",
                              "referenceLocator": "pkg:nuget/Microsoft.Azure.Functions.Worker.ProjectTemplates%404.0.2848"
                            }
                          ],
                          "supplier": "Organization: Microsoft"
                        },
                        {
                          "name": "Azure.Functions.Cli.min.win-x64.4.0.5530",
                          "SPDXID": "SPDXRef-RootPackage",
                          "downloadLocation": "NOASSERTION",
                          "packageVerificationCode": {
                            "packageVerificationCodeValue": "d3d606683a5b22cc83380b4113f7521b7ffaa928"
                          },
                          "filesAnalyzed": true,
                          "licenseConcluded": "NOASSERTION",
                          "licenseInfoFromFiles": [
                            "NOASSERTION"
                          ],
                          "licenseDeclared": "NOASSERTION",
                          "copyrightText": "NOASSERTION",
                          "versionInfo": "160489",
                          "supplier": "Organization: Microsoft",
                          "hasFiles": [
                            "SPDXRef-File--pl-Microsoft.CodeAnalysis.Scripting.resources.dll-3E68F5757837C46794DFB6059B96C360D7524968",
                            "SPDXRef-File--System.Security.Principal.dll-1D11CD22E07DE96E742A87552E6CEE2AC77EE277",
                            "SPDXRef-File--System.IO.Compression.Brotli.dll-28F039A46D292CE935471CFE730FA29248B97438",
                            "SPDXRef-File--Yarp.ReverseProxy.dll-B86D4C114D88C2B271EAA28998E4DF03AB1D2D56",
                            "SPDXRef-File--System.Xml.XDocument.dll-B232B05546FB6C46B5162B0A81F7F756E18FD0AA",
                            "SPDXRef-File--System.Threading.Tasks.Extensions.dll-9E327DDF157B8AD495D8A5384619232FFC0FCB41",
                            "SPDXRef-File--System.Runtime.InteropServices.dll-3094ABCA65BD4D729AFD09C716CD929F2DD6BDFE",
                            "SPDXRef-File--System.Private.DataContractSerialization.dll-5E6C322735F49FA45A2BA1B3C152412BBBB781B1",
                            "SPDXRef-File--System.Net.Ping.dll-D684CE72601635A1A2074F28D508723280C3B322",
                            "SPDXRef-File--System.Collections.Immutable.dll-A79A4E3F6F16760BC1613B60DD3C1EFC5FAF5608",
                            "SPDXRef-File--de-Microsoft.CodeAnalysis.resources.dll-8951D2BC2C4BDBF3C21D55D34E78ED7E1AC85AD1",
                            "SPDXRef-File--System.Security.Permissions.dll-F8EED1FAD4218F32A1251FAC65D42DBED903FC77",
                            "SPDXRef-File--System.Net.dll-58846944B387B38056D499FAAAE6952B2C8674D8",
                            "SPDXRef-File--System.IO.Pipes.dll-82A3AB1ACE5563B7B78358FF48F20A471E95A110",
                            "SPDXRef-File--System.Diagnostics.StackTrace.dll-26708A6B8E832C5E9C06076D9811F80F47967EC7",
                            "SPDXRef-File--System.ComponentModel.TypeConverter.dll-A44F2E3050252F03A7A76F60DA6E1EE2737F39DD",
                            "SPDXRef-File--zh-Hant-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-C21E145EAC488594EE6D8C7E2C85EA7E47A0DEE7",
                            "SPDXRef-File--tools-python-packapp-distlib---init--.py-BF0C570483CBE9AC173790CEB30ED8127595A11E",
                            "SPDXRef-File--tools-python-packapp-distlib-scripts.py-79A05BFDF90FEF490CB8D4F92A4F3F8CFFEA8048",
                            "SPDXRef-File--System.Runtime.Serialization.Json.dll-6DCA07D490ACC18723FB9F841CE7C40EE0FB065C",
                            "SPDXRef-File--System.Reflection.DispatchProxy.dll-416F565F616AE79F73294416E2C21445E3290C38",
                            "SPDXRef-File--Microsoft.Identity.Client.dll-C57D83CFF7A263DC64044FFA676AC6182621EE63",
                            "SPDXRef-File--Microsoft.Extensions.FileProviders.Physical.dll-561BD6478B3EA3A9D2C5257DD602F70D27D11BC2",
                            "SPDXRef-File--Microsoft.Extensions.DependencyInjection.dll-E886B426AF8488308D47B68B101F4FB4DFE5AAA1",
                            "SPDXRef-File--zh-Hant-Microsoft.CodeAnalysis.resources.dll-A00F986ED3707EAC6031137F7FBD7D72B829E7E2",
                            "SPDXRef-File--fr-Microsoft.CodeAnalysis.Scripting.resources.dll-FDA2FFAE375FD0F5DF67E9B2558FB65E4124D14B",
                            "SPDXRef-File--System.Diagnostics.Contracts.dll-B7E1B3426A4C714B2E5720773CD0FBA32BAA088D",
                            "SPDXRef-File--NuGet.ProjectModel.dll-7D4E51A053453C3A896A31197ACB1E2151F18A26",
                            "SPDXRef-File--mscordaccore.dll-60659D082531F728C16BC3959011CB744802C6BF",
                            "SPDXRef-File--pl-Microsoft.CodeAnalysis.resources.dll-834EBF2F07FF84816E9E5C74946673BC0BA71D86",
                            "SPDXRef-File--ja-Microsoft.CodeAnalysis.resources.dll-6CC78EC90FD50F26B4546469BB6902055D2C9E12",
                            "SPDXRef-File--System.Xml.Serialization.dll-71FA7BB0EEE7A777F2FDD2E43EAF884A9DF22A59",
                            "SPDXRef-File--System.Threading.Tasks.dll-8D6DD83682022BDC2D740F04729E6A143491E8A2",
                            "SPDXRef-File--System.Security.Cryptography.Encoding.dll-28E2D2873F68932DC31F423A000EBBDA19303BED",
                            "SPDXRef-File--Microsoft.Extensions.Localization.dll-2488AD4970DFD16DFB575B6707C63F54D56BE637",
                            "SPDXRef-File--tr-Microsoft.CodeAnalysis.Scripting.resources.dll-FA6D246A5AA98FDE88779E859C344D1D9187B56A",
                            "SPDXRef-File--System.Xml.ReaderWriter.dll-6FF18EF0A2797487E3E41CB1F0F0E01DC09C4A96",
                            "SPDXRef-File--System.Transactions.Local.dll-8C25AA55E045A89EF1812CA52A7571C5A43D9AB0",
                            "SPDXRef-File--Microsoft.Azure.AppService.Middleware.NetCore.dll-E0D86083C24B90E39E322BEE01FFEB87A77FBEAD",
                            "SPDXRef-File--pt-BR-Microsoft.CodeAnalysis.CSharp.resources.dll-9B8AA02CD09AD270BDCCFDA1CDDB21E116552F6D",
                            "SPDXRef-File--Microsoft.AspNetCore.Mvc.Razor.Extensions.dll-0447239E10E80976E2BD91FE6D5B422BFA9E0795",
                            "SPDXRef-File--System.Threading.Tasks.Dataflow.dll-80A981046ABFF0108DF25D663A20B9487929F200",
                            "SPDXRef-File--cs-Microsoft.CodeAnalysis.CSharp.resources.dll-FEFBC8B90AE15D9201FE849CFBBFE784331D72EF",
                            "SPDXRef-File--System.IdentityModel.Tokens.Jwt.dll-81F13AE91DC274B64ABF33DF572B058F3E3A86A7",
                            "SPDXRef-File--System.Drawing.Common.dll-C8DA45F6DAF200C2E287FC86D3F81A74950A9A39",
                            "SPDXRef-File--dbgshim.dll-C2C870F1817189141C0D16C9DE8EE2C7C364633E",
                            "SPDXRef-File--System.Xml.XmlDocument.dll-A08C499ABBD7694BA075FD7D2D85EADE993E3031",
                            "SPDXRef-File--System.Diagnostics.PerformanceCounter.dll-9DE0ED2DA7662EB219E5302E8EA687420905AB79",
                            "SPDXRef-File--System.Web.HttpUtility.dll-C52988C473D228F9953DF2CC3400AB55F793256E",
                            "SPDXRef-File--System.Security.Cryptography.OpenSsl.dll-0AC91F1CF0E676EC9D2E4D4FECDB508018146A2E",
                            "SPDXRef-File--System.Resources.Reader.dll-AA60B1B7BF5219105189A4EADAE1BDCE5566FDBF",
                            "SPDXRef-File--System.Drawing.Primitives.dll-3BD10E67EEB9B1840B3BDEE0D2DE772E83B8185E",
                            "SPDXRef-File--Newtonsoft.Json.Bson.dll-0ED43A73F49E0DF7B2FA681A627CAD7E25074165",
                            "SPDXRef-File--Microsoft.VisualBasic.Core.dll-7C927C00CB74A898CC7DDEF573FAEFD6EE9632C1",
                            "SPDXRef-File--System.ValueTuple.dll-8F5F9BA661457A9AD484C072BB6C3BDD8AE24F8D",
                            "SPDXRef-File--System.Text.Encoding.Extensions.dll-DEF428287EC14D269097C00BB5F75C39E27CB62F",
                            "SPDXRef-File--zh-Hant-Microsoft.CodeAnalysis.CSharp.resources.dll-894DC335A970B974E5DAE5ECFFDEC4D734086563",
                            "SPDXRef-File--zh-Hant-Microsoft.CodeAnalysis.Scripting.resources.dll-A5E5EB5E4B522536229B73079F33A6A41346FCDD",
                            "SPDXRef-File--ja-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-BAEFFB6D31C439DB9B438C169F6E8A9C22DA1DFD",
                            "SPDXRef-File--System.Runtime.Serialization.Formatters.dll-DD32242BB9CC64E9A8C997BA13ECA6B9481DE5C3",
                            "SPDXRef-File--func.exe-762099EAB389378FC78308ADD5EDC4EB55F58805",
                            "SPDXRef-File--System.Threading.Tasks.Parallel.dll-D694BD9133E4AB8865FA151A7A6B62A41F0B29FF",
                            "SPDXRef-File--System.Data.DataSetExtensions.dll-00385EC65383D15F0AC067E2DE9B70D981968C52",
                            "SPDXRef-File--Azure.Security.KeyVault.Secrets.dll-B0FCC112C18E8127CE88394C1171FE24B96DB7B9",
                            "SPDXRef-File--System.ComponentModel.EventBasedAsync.dll-E38DF058C91C4B1852E00C7261958009FDBEDA6C",
                            "SPDXRef-File--zh-Hans-Microsoft.CodeAnalysis.resources.dll-A0A87FC50579F6D9E8B9BEFA04BFD62342F422D6",
                            "SPDXRef-File--tools-python-packapp-distlib--backport-tarfile.py-4133DAC6FF6D37EA05357CA4B6425704DD5BAD41",
                            "SPDXRef-File--tools-python-packapp-distlib-w32.exe-525DD15CDEEC20966D61C5F0A81667CD931349CB",
                            "SPDXRef-File--tools-python-packapp-distlib-markers.py-F1EC9284AB565840B482D0CF5247700653989973",
                            "SPDXRef-File--templates-net-isolated-itemTemplates.4.0.2848.nupkg-06BDCF077AD6509DDB8C707A44771855E5DEF70A",
                            "SPDXRef-File--pt-BR-Microsoft.CodeAnalysis.Scripting.resources.dll-938AE8F7F61DA9FFABB1B1B41D52146E0F75CED9",
                            "SPDXRef-File--ko-Microsoft.CodeAnalysis.Scripting.resources.dll-44BC63926927C05292F6B27B53F1DDEE4FDAF563",
                            "SPDXRef-File--it-Microsoft.CodeAnalysis.Scripting.resources.dll-25EAF43799F7648C3CFD1042C0100DB3900B5756",
                            "SPDXRef-File--es-Microsoft.CodeAnalysis.Scripting.resources.dll-D89E2F4281931F1D783831D47CD2E6F65922879E",
                            "SPDXRef-File--cs-Microsoft.CodeAnalysis.Scripting.resources.dll-6D74005A30F9A3F08D7B48605F9AB6342F813FEA",
                            "SPDXRef-File--System.Xml.XPath.XDocument.dll-C6DD725F18988C53D397409BA89E2558D80F0893",
                            "SPDXRef-File--System.Xml.dll-15A5AFF0C450F1CE833F02AA9DC64547E6CD6AD5",
                            "SPDXRef-File--System.Threading.Timer.dll-8760F4E0970CAFA164927245CA781E57F6E9CD84",
                            "SPDXRef-File--System.Threading.dll-F35B5B16A030EA1C08E3D3FAA456782B384F541D",
                            "SPDXRef-File--System.ServiceProcess.dll-3B784FAB584E41D62F072F6779046C291574A8FA",
                            "SPDXRef-File--System.Security.Cryptography.X509Certificates.dll-8DE25C84496121222A74390E951BA47CAA6206AF",
                            "SPDXRef-File--System.Security.Cryptography.Algorithms.dll-2B48822F64D13BDF4C74BA6812FCCE9E88A8135E",
                            "SPDXRef-File--System.Runtime.Numerics.dll-E710159EDF99F7DBE046716F70307CB7D62A4277",
                            "SPDXRef-File--System.Runtime.CompilerServices.VisualC.dll-911E564226EA9C6A4D6184A244E7064FC8877795",
                            "SPDXRef-File--System.Reflection.Extensions.dll-5D159045FF1EDC22A9F7411A9F9E4B8AB61F82E1",
                            "SPDXRef-File--System.Reactive.Core.dll-BCDF44596F669E9EAD4B9685A17AAA37BE82BF70",
                            "SPDXRef-File--System.Numerics.dll-D46E325286CB7189ACE87891E88845A59C23E225",
                            "SPDXRef-File--System.Net.Security.dll-E486811EF9E742BFE3650FF7F7DB0781B2EC753B",
                            "SPDXRef-File--System.Net.HttpListener.dll-48A7BF39618040AEC99E3037D653541100478E6B",
                            "SPDXRef-File--System.Linq.Parallel.dll-EBBD55DF1032BEC37DB81493E964CF331191D2B9",
                            "SPDXRef-File--System.IO.IsolatedStorage.dll-AB1E50B7FA0FEDEA27FEE2F9ED0F2E110315B795",
                            "SPDXRef-File--System.IO.Compression.ZipFile.dll-B5A1A3EF460670E9BC512A577DED9E682C0C45DB",
                            "SPDXRef-File--System.Globalization.dll-498DD71653CF1FEC20079B5303B141AA2207048A",
                            "SPDXRef-File--System.Diagnostics.Tracing.dll-063A2DCCCD6C657C8427E0F0310DFF0C741A5977",
                            "SPDXRef-File--System.Diagnostics.EventLog.Messages.dll-1F2FDC21880E4FB0231A907E984B737EFD933839",
                            "SPDXRef-File--System.Core.dll-6F5C05DFE409E6D98FDF43AD324C9982F5F46E0F",
                            "SPDXRef-File--System.ComponentModel.DataAnnotations.dll-4AA42F54A5EE6AD7EB278E95A496F6E6880671FA",
                            "SPDXRef-File--System.AppContext.dll-962A66873AB0294E48DC5D9E4783643D861476FE",
                            "SPDXRef-File--NuGet.DependencyResolver.Core.dll-9E3CF59750C7D72E0CFAED3BDF27740C166D806D",
                            "SPDXRef-File--mscorrc.dll-989A5CC0772EF96DEAC09209038A9BAC89EC5CD9",
                            "SPDXRef-File--Microsoft.Win32.SystemEvents.dll-AD004278F0C66CF0086C1024CE46B04852DE6ECA",
                            "SPDXRef-File--Microsoft.OData.Core.dll-F38FD2651A102B6B5F633790E16EEFC2D8033848",
                            "SPDXRef-File--Microsoft.IdentityModel.Logging.dll-215B9C43122007C79FB180EF12573853905E7B4A",
                            "SPDXRef-File--Microsoft.Extensions.Options.DataAnnotations.dll-DF16577307F3D64F60E13C8A54FC2A1BC9874549",
                            "SPDXRef-File--Microsoft.Extensions.Logging.Console.dll-8C55A366D34BD8E7E73B4F6ABC6420A82C4D448F",
                            "SPDXRef-File--Microsoft.Extensions.Http.dll-55ABB71BE2F14CA224C501493E94014CA5CD3888",
                            "SPDXRef-File--Microsoft.Extensions.Features.dll-07DBCE3917197DBD9E0EDF4FD0C091460F403E33",
                            "SPDXRef-File--Microsoft.Extensions.Configuration.KeyPerFile.dll-B2F8459463EFA5F7F6ED0AA8F9CDA973C925B06A",
                            "SPDXRef-File--Microsoft.Extensions.Configuration.Abstractions.dll-10FB1C783528AE3A2B63065004714E65898D1FFD",
                            "SPDXRef-File--Microsoft.CodeAnalysis.Razor.dll-EC090A55A44DBCF8AD08443566B81381EB7BE513",
                            "SPDXRef-File--Microsoft.Azure.WebJobs.Script.WebHost.dll-B63D96A3A5A7520FFF9A684408E6091E7C8FB333",
                            "SPDXRef-File--Microsoft.Azure.WebJobs.Extensions.Timers.Storage.dll-4F272A52A5997BDC9DA82C6B9689127E72859F73",
                            "SPDXRef-File--Microsoft.Azure.Cosmos.Table.dll-3C079285531FD298D341FF1D14BC2B4B48716866",
                            "SPDXRef-File--Microsoft.AspNetCore.WebUtilities.dll-5369865B42BC327AE4ED3C315925A9ED141193D6",
                            "SPDXRef-File--Microsoft.AspNetCore.Server.Kestrel.Transport.Sockets.dll-B4A274FC1DB502CBA0BAD04BD982DE5D0695D527",
                            "SPDXRef-File--Microsoft.AspNetCore.Routing.Abstractions.dll-4D9A7353B89483301AE40BA547C9795048C0807F",
                            "SPDXRef-File--Microsoft.AspNetCore.Mvc.WebApiCompatShim.dll-D441290E4FDFE93EC731FF99DE2D3057C103AF83",
                            "SPDXRef-File--Microsoft.AspNetCore.Mvc.Formatters.Xml.dll-1DDAEA19835E9D2A0CA8855430245B90C6DD0137",
                            "SPDXRef-File--Microsoft.AspNetCore.Metadata.dll-AF1C4C1C85526E337018D6AAFD45AD7825583137",
                            "SPDXRef-File--Microsoft.AspNetCore.Http.Results.dll-7A5A634277D535441FE2E66DC3A81EFA96F7E4E4",
                            "SPDXRef-File--Microsoft.AspNetCore.Hosting.Server.Abstractions.dll-6848E2C2DFA54276E83839D2279AC528B0179C61",
                            "SPDXRef-File--Microsoft.AspNetCore.DataProtection.Extensions.dll-3ED56DDCD799C0E5EE1202C1E2AC592154ED8AC4",
                            "SPDXRef-File--Microsoft.AspNetCore.Components.Web.dll-2D6EB53C2F204A756087212892348AB831C9325C",
                            "SPDXRef-File--Microsoft.AspNetCore.Authentication.JwtBearer.dll-A8EE0E7B0CCA26401B1C83E35E37EE1B13CB2F79",
                            "SPDXRef-File--Microsoft.ApplicationInsights.AspNetCore.dll-B16BE755C2F4C66E324A75C5B213163C13CCEF31",
                            "SPDXRef-File--hostpolicy.dll-86680EBF9C2CD065F94538B0F0A053D3A6DB14FB",
                            "SPDXRef-File--gozip.exe-32DFA2D3D08ECE9A766E55D4A11CA2C244A8220C",
                            "SPDXRef-File--Dynamitey.dll-2EBA0B11C2DBF7A83FA401AF6B5EA0793E48D3A2",
                            "SPDXRef-File--clrjit.dll-657DA8B47CAA9D49C4A6C89A01DA1F0833ADD5E9",
                            "SPDXRef-File--aspnetcorev2-inprocess.dll-4A8D4198335E7D79BC0265518DB6A99C33B4EE9E",
                            "SPDXRef-File--api-ms-win-crt-multibyte-l1-1-0.dll-D3349409EC717F942769BA67FECA40557C1423D0",
                            "SPDXRef-File--api-ms-win-core-util-l1-1-0.dll-66CE7A59B82702875D3E7F5B7CF8054D75FF495F",
                            "SPDXRef-File--api-ms-win-core-processthreads-l1-1-1.dll-0B5B08CDF6E749B48254AC811CA09BA95473D47C",
                            "SPDXRef-File--api-ms-win-core-heap-l1-1-0.dll-E88F876C9E36D890398630E1B30878AF92DF5B59",
                            "SPDXRef-File--api-ms-win-core-datetime-l1-1-0.dll-400A1F44CD4354DEA0117E79EC04B006D6141B36",
                            "SPDXRef-File--System.Security.Principal.Windows.dll-DC81857EF0D5D5C19463D152AC9D6C8082FDE0D9",
                            "SPDXRef-File--System.Security.Cryptography.Pkcs.dll-8F5DA6A4877C7AF58BC3DA02FBC5AF8C056A115D",
                            "SPDXRef-File--System.Runtime.Serialization.Xml.dll-E172A00DED7491935E886727EA99434128D2A04D",
                            "SPDXRef-File--System.Runtime.InteropServices.RuntimeInformation.dll-60DDC9EC22C76D7B07ACFAA7A3D2EDE507168F42",
                            "SPDXRef-File--System.Resources.ResourceManager.dll-A52329D62D9B47DF1BA71C9B82B3A48B5A7EF704",
                            "SPDXRef-File--System.Reflection.Emit.dll-377EB50E2BA6553C33F8215B04B2CF147234A7DD",
                            "SPDXRef-File--System.Private.Uri.dll-C14DAFBA9F721507814830ADC32379CAB06029D4",
                            "SPDXRef-File--System.Net.WebProxy.dll-9E251150E9639DFE002BE0345A580C040A7A12A7",
                            "SPDXRef-File--System.Net.Primitives.dll-7A32A7A53360ABDAA89A86F77F73657F9C58AD78",
                            "SPDXRef-File--System.Net.Http.dll-520A719987D3A3B3D8FE61772B76DD0C9E67CCBE",
                            "SPDXRef-File--System.IO.UnmanagedMemoryStream.dll-A8785D26290801E9F183F420C7E7252D602B4A0C",
                            "SPDXRef-File--System.IO.FileSystem.Primitives.dll-C2F4ABD15AF472A7495F885AAD1A25FAB15F9BFF",
                            "SPDXRef-File--System.IO.Compression.dll-CCF1D82EF368278AC9F8E14CE924D373B9BE97FD",
                            "SPDXRef-File--System.Dynamic.Runtime.dll-E95FBE43ABE48311D5E01472EF3040F925F18809",
                            "SPDXRef-File--System.Diagnostics.TextWriterTraceListener.dll-F73F335B4F59B7D25A224833A0AF54076C05A60E",
                            "SPDXRef-File--System.Diagnostics.Debug.dll-1C209D0B50CF99E8A16A64FFDBFB06BD4FAD85FD",
                            "SPDXRef-File--System.Configuration.ConfigurationManager.dll-2132451E6DC8B1C18568181DDB5D697A491EF7FA",
                            "SPDXRef-File--System.Collections.NonGeneric.dll-4CF4918D8AFC36DD1DE931FBF4F3FB977A320131",
                            "SPDXRef-File--NuGet.Protocol.dll-A7A4CA6D2215273F2DCA356B8E29F352F791F022",
                            "SPDXRef-File--Newtonsoft.Json.dll-3DF82EBBA50086DE83AEE27C63255E80F2D73F3B",
                            "SPDXRef-File--mscordaccore-amd64-amd64-6.0.2623.60508.dll-60659D082531F728C16BC3959011CB744802C6BF",
                            "SPDXRef-File--Microsoft.VisualBasic.dll-E1B3C77FFA565A735BFAFD66A70871A0988ADD6C",
                            "SPDXRef-File--Microsoft.JSInterop.dll-23D4E2156FEAB74DDDCE974A643CFE2EDBDEA40E",
                            "SPDXRef-File--Microsoft.Identity.Client.Extensions.Msal.dll-3BCB3686A3264FEA39DCEF857B4226DB6E1DF2B1",
                            "SPDXRef-File--Microsoft.Extensions.Logging.TraceSource.dll-5DD3E4594D10AECEFF91411BF598D831896B9ED3",
                            "SPDXRef-File--Microsoft.Extensions.Logging.Abstractions.dll-A847DE1CDB20C6569AE247E2DFF1A7F0E5A609A7",
                            "SPDXRef-File--Microsoft.Extensions.FileSystemGlobbing.dll-1BC450942E56AF6CAC76B0F487168CAE67FBE5BF",
                            "SPDXRef-File--Microsoft.Extensions.DependencyModel.dll-5B29874EEF83AA081C896AF8CD685152402D1BA7",
                            "SPDXRef-File--Microsoft.Extensions.Configuration.FileExtensions.dll-2EC58248244ED63B216614AAF0F46721303D6823",
                            "SPDXRef-File--Microsoft.Extensions.Azure.dll-18A131ABA7C14A1BA4FE149F86B85D78AE66AAA9",
                            "SPDXRef-File--Microsoft.CodeAnalysis.CSharp.dll-C5B2C78D21FFB125732DD6645650A3F0279F85E1",
                            "SPDXRef-File--Microsoft.Azure.WebJobs.Script.Abstractions.dll-074B816E603278ACBBA2C990F2AF766EB967BF7D",
                            "SPDXRef-File--Microsoft.Azure.WebJobs.dll-5809F0EBE1A6CB25D22A64240BA7FAEA04A62FDC",
                            "SPDXRef-File--Microsoft.Azure.AppService.Proxy.Client.dll-7BF3ABCF75F36F79CC12D9C09F0F823679ABEBD6",
                            "SPDXRef-File--Microsoft.AspNetCore.SignalR.Protocols.Json.dll-D136FC975E6D97DA3D5ED1E86C977C8A64CED8A9",
                            "SPDXRef-File--Microsoft.AspNetCore.Server.Kestrel.Core.dll-83ECD106FCB581E718E2BD80071748E72ACB4CFC",
                            "SPDXRef-File--Microsoft.AspNetCore.ResponseCaching.dll-7B7E2AD4BC2EB6ADDDA1DDA923DDEE6548DFEF89",
                            "SPDXRef-File--Microsoft.AspNetCore.Mvc.RazorPages.dll-01F4AD5341CCB9B71F6DB33CDB3B489FFF46E6C4",
                            "SPDXRef-File--Microsoft.AspNetCore.Mvc.DataAnnotations.dll-31A8BBB7D0687EBF997F8E80A3AE7ACCD5EB2593",
                            "SPDXRef-File--Microsoft.AspNetCore.JsonPatch.dll-C5B81C5E5F50B272BAB343D7D7D343796E651D86",
                            "SPDXRef-File--Microsoft.AspNetCore.Http.dll-3BF471616AE58FD5F993ACED5499D8804DEAEC25",
                            "SPDXRef-File--Microsoft.AspNetCore.HostFiltering.dll-9C6946429432375E28747F1E9EB01904BE5C2D75",
                            "SPDXRef-File--Microsoft.AspNetCore.Cryptography.KeyDerivation.dll-1295F1C21D02FC3D5B9682C1F6D0FD87E2A0138E",
                            "SPDXRef-File--Microsoft.AspNetCore.Components.dll-A151424A4096FD1066143F8F94D8327718EB620F",
                            "SPDXRef-File--Microsoft.AspNetCore.Authentication.Cookies.dll-F78C48E5D0B1BCD4CFD9CA9FE67D2912E4290CB7",
                            "SPDXRef-File--Microsoft.AI.PerfCounterCollector.dll-D4C5FD15918DD4792642B45B3F76F49D83A25967",
                            "SPDXRef-File--Grpc.Net.ClientFactory.dll-8B5D554B6975CA5616691D24BE9B39F8D03836C7",
                            "SPDXRef-File--func.pdb-E0AA7D8A09E4E771BEFCB044267AC1AD1B68135D",
                            "SPDXRef-File--DotNetZip.dll-43456419D456F797C858676F851D917B6B831CD6",
                            "SPDXRef-File--Azure.Storage.Blobs.dll-37149FA992D8D0634725EE96FB69836B11B20131",
                            "SPDXRef-File--api-ms-win-crt-string-l1-1-0.dll-DB2D37F3C04A2C2D4B6F9B3FD82C1BE091E85D2C",
                            "SPDXRef-File--api-ms-win-crt-heap-l1-1-0.dll-B46152E70D5D3D75D61D4CCDB50403BD08BB9354",
                            "SPDXRef-File--api-ms-win-core-synch-l1-2-0.dll-15688BF3C9330309EC5EA602C0AD5AF1FD68BC30",
                            "SPDXRef-File--api-ms-win-core-namedpipe-l1-1-0.dll-EFD8445656A0688E5A8F20243C2419984BB7743E",
                            "SPDXRef-File--api-ms-win-core-file-l1-2-0.dll-3C9909332E94F7B7386664A90F52730F4027A75A",
                            "SPDXRef-File--AccentedCommandLineParser.dll-4238E9697D7D977970BD588E1B48F654E2B8C8B1",
                            "SPDXRef-File--tr-Microsoft.CodeAnalysis.resources.dll-CE343ADF483DE76D6D7DA3FAF0FBE25AE358B906",
                            "SPDXRef-File--tools-python-packapp-distlib--backport-misc.py-984ED95559D8839532093DA0DCCA3BF37F49CA77",
                            "SPDXRef-File--tools-python-packapp-distlib-t32.exe-C345479D6DC53A102CCB05259C0C858A1DDD7D8E",
                            "SPDXRef-File--tools-python-packapp-distlib-database.py-431F3A3DD6A71B4D33F08CD844BF331D306E4952",
                            "SPDXRef-File--ja-Microsoft.CodeAnalysis.Scripting.resources.dll-637E58E0DC54D0DB0DFC436C44B912DD7467087D",
                            "SPDXRef-File--de-Microsoft.CodeAnalysis.Scripting.resources.dll-3D85452F7E8C3A63C212CA6E9EFB390A9973DDCB",
                            "SPDXRef-File--System.Web.dll-53090F9C69E08AAC934A7B7294264322D1D4FFC9",
                            "SPDXRef-File--System.Text.Encodings.Web.dll-4A18B7F40BC37A4F9DBE5B33A502C228E95B3EF8",
                            "SPDXRef-File--System.Runtime.Serialization.Primitives.dll-24B1CDA953A0282FABC6A2E203E2478789079B6B",
                            "SPDXRef-File--System.Reflection.dll-37B710DA8CCF485FD80CD175CFA5D847E1920CF6",
                            "SPDXRef-File--System.Runtime.Handles.dll-9277AEE249A7335FB8538D48724473223C8F4250",
                            "SPDXRef-File--System.Reflection.TypeExtensions.dll-78FF8B89263A94CC57EBEF217447CABBC3CF57C0",
                            "SPDXRef-File--System.Private.CoreLib.dll-9B3BF2E9FA7DC0701FF53EE7A92D0539BB9D5093",
                            "SPDXRef-File--Microsoft.IdentityModel.Validators.dll-3719D88F7B40B994C76FB141263BBFC5FA863BE2",
                            "SPDXRef-File--Microsoft.Extensions.Configuration.EnvironmentVariables.dll-3FBECD3B8AECDD582FB6AE977734DDE40054402B",
                            "SPDXRef-File--Microsoft.Build.Framework.dll-EFF7D0B308A2F70C97F0B035CB28874FEDA113D2",
                            "SPDXRef-File--tools-python-packapp-distlib--backport-shutil.py-2E56E046FE49365DBD8AF18FC25824B53F6C4467",
                            "SPDXRef-File--tools-python-packapp-distlib-t64.exe-0CE7E1172989A55D9CC07E204AF0B00B22D2EA7C",
                            "SPDXRef-File--Microsoft.Azure.WebJobs.Rpc.Core.dll-6592B7D3B13D8170EE3F472D1B0F6984420F805A",
                            "SPDXRef-File--tools-python-packapp-distlib-wheel.py-01886EC499A3A93938EC590DC757A2D46BE33610",
                            "SPDXRef-File--tools-python-packapp-distlib-resources.py-C0A1E73FBAACB48DD606B30CA01EE4E3621C9394",
                            "SPDXRef-File--ru-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-D3E0CC6565AF0619ED7C6994FF6AC44606BD9EB7",
                            "SPDXRef-File--de-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-CFEE243159E8ACFFAFBE05A1C05C29F0A94C8865",
                            "SPDXRef-File--Microsoft.AspNetCore.SignalR.dll-3EB5F00C88720949DC835583363DC2B4809A4F1D",
                            "SPDXRef-File--Microsoft.AspNetCore.Server.IISIntegration.dll-C4E8B44521127338A24C5C9E6EA93AC3450536F8",
                            "SPDXRef-File--Microsoft.AspNetCore.Identity.dll-454B2C74FB887D329E217B7BFAC2CC3021757648",
                            "SPDXRef-File--System.Text.Encoding.dll-06439408345D3873722FE2FD501418D8FAE4FBEF",
                            "SPDXRef-File--System.Security.dll-73EE68DBD74CD2B1B89A79226D7F9589DB27F21C",
                            "SPDXRef-File--Microsoft.AspNetCore.Http.Connections.dll-275E07BBDFFC23CC1ED241D1FFF939952B13D084",
                            "SPDXRef-File--it-Microsoft.CodeAnalysis.CSharp.resources.dll-0596D95674C26DF0A67812905AD1EF4DB17D005A",
                            "SPDXRef-File--System.Runtime.Extensions.dll-FD45D551CAE0D6BBFD74A9D9C9651B38424CB366",
                            "SPDXRef-File--System.Reactive.Linq.dll-91A43D0979C1BB06AA3998AF2585EA70E1B46FB8",
                            "SPDXRef-File--System.ObjectModel.dll-8DD2AC179673E7B9D898847F6F7EFF42ECE74D31",
                            "SPDXRef-File--System.Net.Sockets.dll-6F06E531A48024AFC84080E0CC1AC05ACB2809C7",
                            "SPDXRef-File--System.Net.NameResolution.dll-8396FC3F9035CB785228A6AFF21097787003FF36",
                            "SPDXRef-File--api-ms-win-crt-stdio-l1-1-0.dll-59753556F471C5BF1DFEF46806CB02CF87590C5C",
                            "SPDXRef-File--api-ms-win-crt-filesystem-l1-1-0.dll-C9D36103BE794A802957D0A8243B066FA22F2E43",
                            "SPDXRef-File--api-ms-win-core-synch-l1-1-0.dll-645823B0332ADDABA5E4EF40D421B2DA432FDA5E",
                            "SPDXRef-File--api-ms-win-core-memory-l1-1-0.dll-9B2D0080EDA4BA86A69B2C797D2AFC26B500B2D3",
                            "SPDXRef-File--api-ms-win-core-file-l1-1-0.dll-F2A6740BA149A83E4E58E1E331429FA3EB44FBA0",
                            "SPDXRef-File--System.Collections.Concurrent.dll-34F1080DD190C007236E0341298F20EB6D78E96C",
                            "SPDXRef-File--System.Text.Json.dll-894BD36BEBD581CF7C7DE052345D7F66A8EAADBB",
                            "SPDXRef-File--NuGet.LibraryModel.dll-8A512F6C8D119C5F2010A7BEC90453FC3A4759D8",
                            "SPDXRef-File--NCrontab.Signed.dll-9AD88B75C8337CC7CA9D5ECC2B21B5C62EF787D1",
                            "SPDXRef-File--Mono.Posix.NETStandard.dll-58B0E4C61FEFC039C58691E728C73E225F22690D",
                            "SPDXRef-File--Microsoft.Security.Utilities.dll-AAE3C761268DFD6235C5474AF0B7DDEB648A9111",
                            "SPDXRef-File--Microsoft.IdentityModel.Protocols.OpenIdConnect.dll-CDD5AC70A93CD2161B777B1EF287A28257434B8B",
                            "SPDXRef-File--Microsoft.Extensions.Primitives.dll-1AACC5337B90D243BD26A646BCB810AC5FF6B2A2",
                            "SPDXRef-File--Microsoft.Extensions.Logging.dll-0D431A65AF114215772B4ACFDD5A95C1BB3B89DA",
                            "SPDXRef-File--Microsoft.Extensions.Identity.Stores.dll-56F040090741C97EB66EE668A9C77CCEEEC89661",
                            "SPDXRef-File--Microsoft.Extensions.FileProviders.Composite.dll-B51C53F0837E04F77788D74BC14E406E10A6D64E",
                            "SPDXRef-File--Microsoft.Extensions.Configuration.Xml.dll-2CAC20EA3246162633921AE045680DF0A146F6D3",
                            "SPDXRef-File--Microsoft.Extensions.Configuration.CommandLine.dll-D47BB9DBBD1339A14D89FA3D292A418F9F7FFDA6",
                            "SPDXRef-File--Microsoft.CSharp.dll-FB9F4F524F97F3FD786C77AB9FEA2023EFD8F841",
                            "SPDXRef-File--Microsoft.Bcl.AsyncInterfaces.dll-885973B3CEA40A9ACEBD90E8947EBE49EE4B1B54",
                            "SPDXRef-File--Microsoft.Azure.WebJobs.Host.Storage.dll-109EC652CD576D174217B7D058D69255C9E1482C",
                            "SPDXRef-File--Microsoft.Azure.KeyVault.Core.dll-8CC82B3DFB084FBC61F08A60F03129A16C60247C",
                            "SPDXRef-File--Microsoft.Azure.AppService.Middleware.Functions.dll-AF203FF89C670419CAD2A3CA9FCECB72167BB43E",
                            "SPDXRef-File--Microsoft.AspNetCore.SignalR.Common.dll-18E1D7CBFD940A95D486F62FD4478791242E35E5",
                            "SPDXRef-File--Microsoft.AspNetCore.Server.HttpSys.dll-26873AA615E855FA9FA0F8318C86697BC34280B9",
                            "SPDXRef-File--Microsoft.AspNetCore.Razor.Language.dll-3BC93A301DFAD17D6314800F95ABFAD1F361A8D6",
                            "SPDXRef-File--Microsoft.AspNetCore.Mvc.NewtonsoftJson.dll-C99D621C7797DAE0B0121CEF96AFA4F78707ADC2",
                            "SPDXRef-File--Microsoft.AspNetCore.Mvc.ApiExplorer.dll-B7AE887B3C9E5F42A595D8939C59DD99AF15CC55",
                            "SPDXRef-File--Microsoft.AspNetCore.HttpOverrides.dll-000E74840DB43A6141881F97CB3936D21ABB8CCF",
                            "SPDXRef-File--Microsoft.AspNetCore.Http.Abstractions.dll-ECE47C9EC607DC7C00C6F24F56A6221962328B03",
                            "SPDXRef-File--Microsoft.AspNetCore.Diagnostics.dll-CC1098E6BD0C1E47685E9C3F7939A9915BF102DA",
                            "SPDXRef-File--Microsoft.AspNetCore.CookiePolicy.dll-A493BF5780504C092F33C74D819A794D36C90C79",
                            "SPDXRef-File--Microsoft.AspNetCore.Authorization.dll-1AE7B895450DE10D742B58A71746716B3F816004",
                            "SPDXRef-File--Microsoft.ApplicationInsights.SnapshotCollector.dll-C48A9983915B9D2849519C79C5E08CDC656E1FEB",
                            "SPDXRef-File--libMonoPosixHelper.dll-FC5CC699DB7C6ECF1CF511219D9CCAB88EB50AA8",
                            "SPDXRef-File--Grpc.AspNetCore.Server.dll-A4BE4DDF2A41B6568E5586B7751797A240CC8C67",
                            "SPDXRef-File--func.dll-27527A8259E549E64E4AADA4174219F4C0B3A659",
                            "SPDXRef-File--coreclr.dll-51E46B2D100C88297160D21D904854F8B6028157",
                            "SPDXRef-File--Azure.Core.dll-01FC61E3F0D31FDC4D444EFAED23A22451890C24",
                            "SPDXRef-File--api-ms-win-crt-process-l1-1-0.dll-C10A5360AD5E340D59C814E159EA1EFCBF5BF3EE",
                            "SPDXRef-File--api-ms-win-crt-convert-l1-1-0.dll-6A1FF3405277250A892B79FAED01DCDC9DBF864A",
                            "SPDXRef-File--api-ms-win-core-rtlsupport-l1-1-0.dll-B76B19FE4D3D5D26D2DEE1983D384E26D961180E",
                            "SPDXRef-File--api-ms-win-core-libraryloader-l1-1-0.dll-68ED7B6B5191F53B50D6A1A13513DB780AB19211",
                            "SPDXRef-File--api-ms-win-core-errorhandling-l1-1-0.dll-7DFAB7AD873544F627B42C7C4981A8700A250BD4",
                            "SPDXRef-File--zh-Hans-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-BB31B9D262407DD476B3982B8BAABFD701BED3E3",
                            "SPDXRef-File--tools-python-packapp-distlib--backport-sysconfig.py-E1A43F2AE60C8C5F4A043DCFC3A7A9CD7B541E01",
                            "SPDXRef-File--tools-python-packapp-distlib-version.py-A0BCEBA7C302EDDF924024DD88DA9AC891A63F48",
                            "SPDXRef-File--tools-python-packapp-distlib-manifest.py-123BF09D0DC6B63D0EB99667926AD6FEA08CA060",
                            "SPDXRef-File--templates-templates.json-893F5764F0B8E611F14C8370191CF4649A154307",
                            "SPDXRef-File--pt-BR-Microsoft.CodeAnalysis.resources.dll-B4F81EF1C2C3A5DE84E2DE1989AE1E05E2E6ABD6",
                            "SPDXRef-File--ko-Microsoft.CodeAnalysis.resources.dll-BE67F0F18CAA52E23BBC12CDF2A9E7D36C9C38C0",
                            "SPDXRef-File--it-Microsoft.CodeAnalysis.resources.dll-6E22826B1E74352DA84AAFA7066B28E675F230C7",
                            "SPDXRef-File--es-Microsoft.CodeAnalysis.resources.dll-B89D06036216538FCF8A87686537A758EFB753C1",
                            "SPDXRef-File--cs-Microsoft.CodeAnalysis.resources.dll-632E7187D3A084E8338B08704BC6A4BECD800310",
                            "SPDXRef-File--System.Xml.XPath.dll-FBE6F9D4D334A0950C0130831090F2CE01695C11",
                            "SPDXRef-File--System.Windows.Extensions.dll-B9101BA7E62B0116AC5A7D4064D91F684E25F233",
                            "SPDXRef-File--System.Threading.ThreadPool.dll-8FCCAB38C0767F68E243DC2B573D6CCB1C1D3085",
                            "SPDXRef-File--System.Threading.Channels.dll-7692E1035BF47BCED6CF115270F6F995B1AE1931",
                            "SPDXRef-File--System.ServiceModel.Web.dll-12E0B9574145A6CD257D09BBE3764EB14629E7DF",
                            "SPDXRef-File--System.Security.Cryptography.ProtectedData.dll-40DFBC479D15856E1D324BC34D9C83A0FEE5781E",
                            "SPDXRef-File--System.Security.Claims.dll-9095F6AD9FBA5C7014124D9DEA0CC6DA4917C14E",
                            "SPDXRef-File--System.Runtime.Loader.dll-D35844B5A22012FB14E7C92B7D7F402E441C2CB3",
                            "SPDXRef-File--System.Runtime.CompilerServices.Unsafe.dll-F90384686C4CBAA79CA09506937AB72BAC746D26",
                            "SPDXRef-File--System.Reflection.Emit.Lightweight.dll-CAE6EFF7289E5A5A05EAD90BADBC563ED6DA05ED",
                            "SPDXRef-File--System.Private.Xml.Linq.dll-BD423A211090FC727729F9B492D2777A4755D8E4",
                            "SPDXRef-File--System.Net.WebSockets.dll-982935298666FFB732524BC6D25E2FF430E5DCF5",
                            "SPDXRef-File--System.Net.Requests.dll-69575D561C6EB55849B9DBDEB6AF9FA7FDE58A0D",
                            "SPDXRef-File--System.Net.Http.Json.dll-BDC85FBA7670D55AEAD67D40AEBF21466013A7A2",
                            "SPDXRef-File--System.Linq.Expressions.dll-B2356DDE709EF1B391FC7595CAA544839CD7A2C4",
                            "SPDXRef-File--System.IO.Hashing.dll-8EDF3A7714ED9971396B87B8F057656F0B2C38F4",
                            "SPDXRef-File--System.IO.Compression.Native.dll-12AACE9B4F5F7EAE380D4889472BE4FB427D7A15",
                            "SPDXRef-File--System.Globalization.Calendars.dll-61A5B89D1E49B0459F027277A3E4764FAC499F82",
                            "SPDXRef-File--System.Diagnostics.TraceSource.dll-1D51C0DE701C81394A0B4D041ACCBFAAA3D8DA90",
                            "SPDXRef-File--System.Diagnostics.EventLog.dll-95442C51070B040335F766C78B094BDB42DC1F21",
                            "SPDXRef-File--System.Console.dll-8D30B3923C04FA41232FE24CA6A0D5129DE75F19",
                            "SPDXRef-File--System.ComponentModel.Annotations.dll-37D90786D574208BD613A84D2B61370F10413FB0",
                            "SPDXRef-File--protobuf-net.dll-3AE0EA94626C1C05307629FC045896D2062592A4",
                            "SPDXRef-File--NuGet.Configuration.dll-695512C41C765707E078CC3258AEF592038DDDF2",
                            "SPDXRef-File--mscorlib.dll-AD4924EACB1CA65DB9CA242A83D0319EA77C497B",
                            "SPDXRef-File--Microsoft.Win32.Registry.dll-64A571ED86BAE0E9CB8443E570AB7023442D4BFC",
                            "SPDXRef-File--Microsoft.NET.StringTools.dll-D315A047371F37C5F5A1A9B02DC56B7A8C80D5F9",
                            "SPDXRef-File--Microsoft.IdentityModel.JsonWebTokens.dll-BFF77312DE508716D84E1DA0EF1583B4C337B2C4",
                            "SPDXRef-File--Microsoft.Extensions.Options.ConfigurationExtensions.dll-D5F06972B9D448BF72126601CA5AC4F8AEEC9821",
                            "SPDXRef-File--Microsoft.Extensions.Logging.Configuration.dll-1F94D71647EF502151950118B0270B5A5806E816",
                            "SPDXRef-File--Microsoft.Extensions.Hosting.dll-01BCEB25E8EF18ABB5BA3D9CEBC4AC17E9B87FBD",
                            "SPDXRef-File--Microsoft.Extensions.Diagnostics.HealthChecks.dll-29D5AB8FF9690594DA60A6C206BF6446230F998D",
                            "SPDXRef-File--Microsoft.Extensions.Configuration.Json.dll-FF61175C96DAD663FDB1D4D3B3892FA35445CADF",
                            "SPDXRef-File--Microsoft.Extensions.Caching.Memory.dll-6D30E39A2BCD42AF1C6A097F69AAB22C6007C27B",
                            "SPDXRef-File--Microsoft.CodeAnalysis.dll-33B6319ED1316A64E6AA986D2C3D52AB33510B99",
                            "SPDXRef-File--Microsoft.Azure.WebJobs.Script.Grpc.dll-AC755B88564A24B93A465B4FEC357682C5041060",
                            "SPDXRef-File--Microsoft.Azure.WebJobs.Extensions.Http.dll-64DB68F82B59337026670DB2293747CB247C5CB5",
                            "SPDXRef-File--Microsoft.Azure.AppService.Proxy.Runtime.dll-53E204827F45A0B010A4E938460CD3B274197EF0",
                            "SPDXRef-File--Microsoft.AspNetCore.WebSockets.dll-C02CD6572A9E61643EC42BCF259B39FBF207E0B5",
                            "SPDXRef-File--Microsoft.AspNetCore.Server.Kestrel.Transport.Quic.dll-83392B49331C3D8CF4369EB138243A7A14CCB71F",
                            "SPDXRef-File--Microsoft.AspNetCore.Rewrite.dll-9C46D0AB205983310CD4FA8E4370BCD7F0383ECF",
                            "SPDXRef-File--Microsoft.AspNetCore.Mvc.ViewFeatures.dll-272E600014245F0A4F634AD7E7706F7C734C6DD7",
                            "SPDXRef-File--Microsoft.AspNetCore.Mvc.Formatters.Json.dll-2AB8DF223F5859632B3AA1FB72D0B16C85DCEC79",
                            "SPDXRef-File--Microsoft.AspNetCore.Localization.Routing.dll-707A5D768C1810457AE43F0F7AD23BD2F660402B",
                            "SPDXRef-File--Microsoft.AspNetCore.Http.Features.dll-322651DA6CE61B3B289A6C8D28F65D9615FE5AD6",
                            "SPDXRef-File--Microsoft.AspNetCore.Hosting.dll-6AF7E7B93CE56642A6EBC30F03CF0277237D877B",
                            "SPDXRef-File--Microsoft.AspNetCore.DataProtection.dll-96F08D18FBA4654FB3AC35743B8DBC23324C1DAF",
                            "SPDXRef-File--Microsoft.AspNetCore.Components.Server.dll-007796609E00CD4ADF0DA8C47FC102A7A56F2EB6",
                            "SPDXRef-File--Microsoft.AspNetCore.Authentication.dll-31769F23AAE8AAD99CC1D7850FD91912D44AC948",
                            "SPDXRef-File--Microsoft.AI.WindowsServer.dll-BC38DAD496B52687993FB766D5620F5DD2563E00",
                            "SPDXRef-File--hostfxr.dll-A853B96DF7876934DFAE45EF8CDB8C007151D2B2",
                            "SPDXRef-File--Google.Protobuf.dll-313C2E973028AF7C0F01C4AB8C5013C4EC069E08",
                            "SPDXRef-File--DurableTask.Core.Internal.dll-27216B280ED3FC938A90616A2D771FF9CFD2D410",
                            "SPDXRef-File--clretwrc.dll-DDEE2031D3FD8AB436F2AD0F4A9C9F6315AB3779",
                            "SPDXRef-File--api-ms-win-crt-utility-l1-1-0.dll-BE560F8A63C8E36A7B3FA48FF384F99F69A5D4F7",
                            "SPDXRef-File--api-ms-win-crt-math-l1-1-0.dll-148DDD11A0D366313F75871007057B3F0485AB33",
                            "SPDXRef-File--api-ms-win-core-timezone-l1-1-0.dll-C133DC6416B3346FA5B0F449D7CC6F7DBF580432",
                            "SPDXRef-File--api-ms-win-core-processthreads-l1-1-0.dll-2E4436DBE18D943416A388777D05BFE5CB553DE7",
                            "SPDXRef-File--api-ms-win-core-handle-l1-1-0.dll-4F240C6133D491A4979D90AFA46C11608372917F",
                            "SPDXRef-File--api-ms-win-core-console-l1-2-0.dll-0487AA5E7D283A8840F3005D1E24E8C9ED140974",
                            "SPDXRef-File--zh-Hans-Microsoft.CodeAnalysis.Scripting.resources.dll-5FDE8C6B8297AE6C053BBB57551EA299D73F1A6A",
                            "SPDXRef-File--tools-python-packapp-distlib--backport---init--.py-3BB82D0AFA4311205C0384CA0FBD4E0ED65BE296",
                            "SPDXRef-File--tools-python-packapp-distlib-w64.exe-B10D53DCCEC179109AFF61B86ECCA65BE816F3C4",
                            "SPDXRef-File--tools-python-packapp-distlib-metadata.py-BC1DB6F2BFEDEE3060A0CCFD944A01CE412E6E15",
                            "SPDXRef-File--templates-net-isolated-projectTemplates.4.0.2848.nupkg-3D5375D462B0E37F2C43A88A6605501544F04081",
                            "SPDXRef-File--ru-Microsoft.CodeAnalysis.CSharp.resources.dll-4782E6E8FB65747932DBDEC751AE5BD7801B05D8",
                            "SPDXRef-File--pl-Microsoft.CodeAnalysis.CSharp.resources.dll-28F9F04DA3AE152FA0315025FC75C9271306053B",
                            "SPDXRef-File--ja-Microsoft.CodeAnalysis.CSharp.resources.dll-1D76CC1477E19B71F70BF0D13CA439CB8BD29FAC",
                            "SPDXRef-File--fr-Microsoft.CodeAnalysis.CSharp.resources.dll-1D2BAC7B8CE1D50C914493924213566B100B1D02",
                            "SPDXRef-File--de-Microsoft.CodeAnalysis.CSharp.resources.dll-4E1EDAFAD232E4E2DD69F832DA187E73F2695FF3",
                            "SPDXRef-File--ucrtbase.dll-EBEE2827B5CB153CBBB51C9718DA1549FA80FC5C",
                            "SPDXRef-File--System.Xml.Linq.dll-5EF31054B32247E8AAEC7479EC9222529793104B",
                            "SPDXRef-File--System.Transactions.dll-7A4FF6DB3E8CF44C2FBB37AB53E740437E8F3E75",
                            "SPDXRef-File--System.Threading.Overlapped.dll-E9449D9EF552CADE661D0432F2DDD04FA8D81312",
                            "SPDXRef-File--System.Text.Encoding.CodePages.dll-073C037A7C0ADCA49CBBC4C36DD454334AE0912D",
                            "SPDXRef-File--System.Security.Cryptography.Xml.dll-AA91A619AAADC3992DA391137EDD541F2961EA95",
                            "SPDXRef-File--System.Security.Cryptography.Cng.dll-6E65EB990A2A36AD01F343E1D806CA12DBBFD568",
                            "SPDXRef-File--System.Runtime.Serialization.dll-974B01E30F2246EF57C0A8303A6ADC56A0C36BA4",
                            "SPDXRef-File--System.Runtime.dll-E30747DAC5C971095C444AE48A67E5AA602EF8CF",
                            "SPDXRef-File--System.Reflection.Metadata.dll-0837BF09C51C6EE881CC6D2461A5AE1FB46E1610",
                            "SPDXRef-File--System.Reactive.dll-624D34571FA15762AB38A01E94E74FC26250706C",
                            "SPDXRef-File--System.Numerics.Vectors.dll-87104D6868D352AC143F684D9BC960E1A02273BE",
                            "SPDXRef-File--System.Net.ServicePoint.dll-CFCBB72616607D07B7E7BCE08035688D9CFB4DBD",
                            "SPDXRef-File--System.Net.Mail.dll-BBECEEA7E942A568E5827D2CF2A4A58FC36DD852",
                            "SPDXRef-File--System.Linq.Queryable.dll-903C835424D71CC76DE24C5077D513995C82601C",
                            "SPDXRef-File--System.IO.MemoryMappedFiles.dll-6E4F3F39B14D91AFD378155AFF1019455F96BBA7",
                            "SPDXRef-File--System.IO.dll-35B660E31247269AB7F984FDDB76600A1AC23448",
                            "SPDXRef-File--System.Globalization.Extensions.dll-8E87E2BB2473D4257043DCF1BF7F80B93E461E2D",
                            "SPDXRef-File--System.dll-DD2AA17205A94F3C156FA16EEF1D949017415B1A",
                            "SPDXRef-File--System.Diagnostics.FileVersionInfo.dll-5ACCEED09AF62055F595C16184BEE20BAC22C983",
                            "SPDXRef-File--System.Data.Common.dll-73CF957710BF85D2CA1169F8E3BDCCC70D2CC604",
                            "SPDXRef-File--System.ComponentModel.dll-E8F5CBA035C630BED34D67B18EDF34FC69853E45",
                            "SPDXRef-File--System.Buffers.dll-836DD7E9D82C91DA29917A372F23FE8F4A2D7C66",
                            "SPDXRef-File--NuGet.Frameworks.dll-F4F9D9FCBC5F1B69B7FDD219C132785B318B15FA",
                            "SPDXRef-File--msquic.dll-91EFF42F542175A41549BC966E9B249B65743951",
                            "SPDXRef-File--Microsoft.WindowsAzure.Storage.dll-D8BFF5E67151DC89815176277E24CF2A9D52CE77",
                            "SPDXRef-File--Microsoft.OData.Edm.dll-B9EEEAD03A96FD6D4CDA8D6A267C73031439CFEB",
                            "SPDXRef-File--Microsoft.IdentityModel.Protocols.dll-6B9C4B464D59CDA9B5AD9630E16464E89F8B6FE3",
                            "SPDXRef-File--Microsoft.Extensions.Options.dll-1BE084D4BC73FF222F877297B47EE566FDE5C288",
                            "SPDXRef-File--Microsoft.Extensions.Logging.Debug.dll-88DF1AABA4FD72EFA5191F1573DECDD6F9C29ED3",
                            "SPDXRef-File--Microsoft.Extensions.Identity.Core.dll-FABF0361F21695A59871F671528BCC63EE5F6422",
                            "SPDXRef-File--Microsoft.Extensions.FileProviders.Abstractions.dll-90EBAE37E52DAB1532D185D7912F64F8DBCF74E6",
                            "SPDXRef-File--Microsoft.Extensions.Configuration.UserSecrets.dll-8347A85E2D9CD04B0B05A7526113860C39F7F703",
                            "SPDXRef-File--Microsoft.Extensions.Configuration.Binder.dll-0B55CD974EC8628EE98387EA285EC33F6C92E4E3",
                            "SPDXRef-File--Microsoft.CodeAnalysis.Scripting.dll-9BDEABECDF7B4FDF1B9D65963FCAC940E13D0CD8",
                            "SPDXRef-File--Microsoft.Azure.WebSites.DataProtection.dll-F8B566A120C35E9EF02D5E9E1C15FB53EA13853F",
                            "SPDXRef-File--Microsoft.Azure.WebJobs.Host.dll-73F166A0A3E3A61C8E7E9785F5990B3BDD963813",
                            "SPDXRef-File--Microsoft.Azure.DocumentDB.Core.dll-A575A56D1AE3FF3D949A068A12D5FC8F14E643A2",
                            "SPDXRef-File--Microsoft.Azure.AppService.Middleware.dll-0EF7DDABAEDB8084C05BF67759858242AA63A639",
                            "SPDXRef-File--Microsoft.AspNetCore.Session.dll-B4987654FCD777005B0115DDD738E59C6231B174",
                            "SPDXRef-File--Microsoft.AspNetCore.Routing.dll-07C7A0D550DFE383EC6EED58306AC3006DABA7AE",
                            "SPDXRef-File--Microsoft.AspNetCore.Razor.dll-BECE4327D7ADDEC10782B89D3CAAF89D558A9705",
                            "SPDXRef-File--Microsoft.AspNetCore.Mvc.Localization.dll-456253EF65E2A9818454F1091356B2854DE411E5",
                            "SPDXRef-File--Microsoft.AspNetCore.Mvc.Abstractions.dll-15FDA2FA991D78E452C7C5F183B1F24933B757A4",
                            "SPDXRef-File--Microsoft.AspNetCore.HttpLogging.dll-0B39C2003E6D20A5B8D07A000C1C8FC58096B7CE",
                            "SPDXRef-File--Microsoft.AspNetCore.Html.Abstractions.dll-6383C5CCE827D8F4D8573CBA692F9D18B0B0DCA8",
                            "SPDXRef-File--Microsoft.AspNetCore.Diagnostics.Abstractions.dll-CD89ABA3D441B3141B73E11DC1516F11D1385684",
                            "SPDXRef-File--Microsoft.AspNetCore.Connections.Abstractions.dll-07EE64F742F1B731B61D3A778235283E29D21444",
                            "SPDXRef-File--Microsoft.AspNetCore.Authentication.OAuth.dll-30DF3680880A931FA5EDE9AEC2FF86F08EA51AF9",
                            "SPDXRef-File--Microsoft.ApplicationInsights.dll-18DD61FDB5CF2B0570D0420910E380A969E06CC8",
                            "SPDXRef-File--ImpromptuInterface.dll-27272CC28F5D5245FA43543CDF772E09CABDADED",
                            "SPDXRef-File--Grpc.AspNetCore.Server.ClientFactory.dll-CFAC43ABB038AAD558D886275AD92EC9CC9C6163",
                            "SPDXRef-File--func.deps.json-F58F67AE3220423A163C6B9436593C25CCDD206B",
                            "SPDXRef-File--Colors.Net.dll-CC94B13CAC9B1C594CA59CB008B9F48A1A6DCFD6",
                            "SPDXRef-File--Autofac.dll-9A8922A8F1813A3E22CA054B9F0DEC8DC82BC69D",
                            "SPDXRef-File--api-ms-win-crt-private-l1-1-0.dll-4951CE111CA56994D007A9714A78CDADEEB0DACF",
                            "SPDXRef-File--api-ms-win-crt-conio-l1-1-0.dll-BB69665B3C8714D935EE63791181491B819795CB",
                            "SPDXRef-File--api-ms-win-core-profile-l1-1-0.dll-C10839E941444ED79C2314F90DA34E5742F4E514",
                            "SPDXRef-File--api-ms-win-core-interlocked-l1-1-0.dll-F5BF8B29FA5C7C177DFEC0DE68927077E160C9AB",
                            "SPDXRef-File--api-ms-win-core-debug-l1-1-0.dll-038648798892203B506AB4664BAECA25F78BC43C",
                            "SPDXRef-File--ru-Microsoft.CodeAnalysis.Scripting.resources.dll-291F75CBBE50F8790AAD0E249EEEC60C2B54CA25",
                            "SPDXRef-File--System.Net.WebHeaderCollection.dll-421E35C415F388A86DB86CC8C549CD134FBD00B3",
                            "SPDXRef-File--System.IO.FileSystem.DriveInfo.dll-393FDA5B0825E193D222CA93CDEDEEDAA10E3EE0",
                            "SPDXRef-File--tr-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-E85E559518CBA0A8BD535077AE313C2AA8E85937",
                            "SPDXRef-File--tools-python-packapp-distlib-compat.py-0F5250CC1C29C5147D901F241354D8A8C06A6DBB",
                            "SPDXRef-File--ru-Microsoft.CodeAnalysis.resources.dll-6B17357C20E6B38578C965AF792539AE2CA0C33E",
                            "SPDXRef-File--fr-Microsoft.CodeAnalysis.resources.dll-5DCC502E86D0850BCF69694E3CFA2406445C2B85",
                            "SPDXRef-File--YamlDotNet.dll-829C27A6EC45FDB04D83DFBD6FD98D5595E86EAC",
                            "SPDXRef-File--Microsoft.Extensions.Logging.EventSource.dll-5F84A15660081A5FA112B4AF7AE37458BA1EB3F0",
                            "SPDXRef-File--Microsoft.DotNet.PlatformAbstractions.dll-D63333AFF2861F9FC39F3AB5DE75B7C8D6DD3340",
                            "SPDXRef-File--tr-Microsoft.CodeAnalysis.CSharp.resources.dll-DDDE2609E20E8AD800D037066F995E0C7D3E88CD",
                            "SPDXRef-File--tools-python-packapp-distlib-index.py-DF0AAC19495F85C4DE57F566C009D4A7D9BF97DC",
                            "SPDXRef-File--templates-itemTemplates.4.0.2848.nupkg-7C0BC55F28A79DC878BF659BA720454E20D8DCC2",
                            "SPDXRef-File--Microsoft.Azure.Storage.File.dll-DA7FD190FC1077F83728B022CB71A944F5C83094",
                            "SPDXRef-File--tools-python-packapp---main--.py-291CE257944E1268C117AF0A0E154D28C5BA6F8C",
                            "SPDXRef-File--pl-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-ED2A1799889941E67E6D43E4F196DE1EC0FC1153",
                            "SPDXRef-File--fr-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-7DB8AE52840C164333D6473D60648E233465D3FA",
                            "SPDXRef-File--WindowsBase.dll-70F1DD54523E4844D189283DB75492C8217128F3",
                            "SPDXRef-File--Microsoft.AspNetCore.ResponseCaching.Abstractions.dll-5FD900198958745885B0217D917B1F963E0BB86C",
                            "SPDXRef-File--Microsoft.AspNetCore.Mvc.Cors.dll-46F2DBBD9E6201FC93341DEB43709A42384C40E3",
                            "SPDXRef-File--ko-Microsoft.CodeAnalysis.CSharp.resources.dll-B71C9BE7123A948EFA73D501EB224E0EB9E7440B",
                            "SPDXRef-File--System.Security.Cryptography.Csp.dll-C588BA6023DC4195431A4767F022FFE39E1216FB",
                            "SPDXRef-File--Microsoft.AspNetCore.dll-742695935C3080430F14293E15DF32780E20B27E",
                            "SPDXRef-File--System.Reflection.Primitives.dll-5A7599D558E10AA7842C9EB917867E87CCE37017",
                            "SPDXRef-File--Microsoft.AspNetCore.Cryptography.Internal.dll-CCE6942B4DB54A25B9144A0DD1A816FE67E151AA",
                            "SPDXRef-File--Microsoft.AspNetCore.Components.Authorization.dll-2CFF0E0E1BBBE0266ED268C3A3BD678F3F8134A0",
                            "SPDXRef-File--Microsoft.AspNetCore.Authentication.Abstractions.dll-5934B1D00B3559C4AD8E28937F5847292F02F32E",
                            "SPDXRef-File--es-Microsoft.CodeAnalysis.CSharp.resources.dll-CF8F3374DA1E78ED9B0BE39533F616C5046AE09B",
                            "SPDXRef-File--Microsoft.AI.EventCounterCollector.dll-6DEE4D90E66589C7E0E9BCF90941132C74349990",
                            "SPDXRef-File--Grpc.Net.Client.dll-D0657A8142947A50C26C61E30E05BBCE009A42E2",
                            "SPDXRef-File--System.Memory.Data.dll-899F9273DA7D9CB76D2F86C1FAB545981EC1C97E",
                            "SPDXRef-File--System.IO.Pipelines.dll-35BD4C4B74D9FC3401A5C9CA256614968314762E",
                            "SPDXRef-File--System.IO.FileSystem.AccessControl.dll-F3F322FF1A6CADFEC3C01070B8E62497AEC787E6",
                            "SPDXRef-File--System.Net.WebClient.dll-904E19DDC1A8488722E1D031DF0AF36205AE0159",
                            "SPDXRef-File--System.Net.NetworkInformation.dll-6068955ED0B20726D1040CC688AF34607715FFB2",
                            "SPDXRef-File--System.Memory.dll-269A69E0C3181F5AE641B5BFC711F281D7A1996C",
                            "SPDXRef-File--System.IO.Pipes.AccessControl.dll-BA0CB82771C62F6CC7BA419CB57247816086395D",
                            "SPDXRef-File--System.IO.FileSystem.dll-D348BBCF7FF625E2974D862E55D70A7ABFC611C7",
                            "SPDXRef-File--System.IO.Abstractions.dll-17201E419E7FF36DA62213AE03F69A6815B273F6",
                            "SPDXRef-File--System.Drawing.dll-A17B939716C9D28916F9063492EF8F8AF7C09025",
                            "SPDXRef-File--System.Diagnostics.Process.dll-75E8322E044EFB6875C5794B1CD03F01266FCE80",
                            "SPDXRef-File--System.Data.dll-7AAD9493BEB62FF51D614A70EC5ED66576E20C03",
                            "SPDXRef-File--System.ComponentModel.Primitives.dll-7367C35A57C0E04F05F8BBF1F21B3A00F2894F81",
                            "SPDXRef-File--System.Collections.dll-06B387412BE9284C85884E0943A4F9BECAF9E9EE",
                            "SPDXRef-File--NuGet.Packaging.dll-CBB0A96551044278C7AFD531E5394526EA729493",
                            "SPDXRef-File--netstandard.dll-366E77DD0F8406CB274A866355D8394E606FBDFD",
                            "SPDXRef-File--MonoPosixHelper.dll-5FFC52328FE7551CA778AB4329A09EA9FC2288F7",
                            "SPDXRef-File--Microsoft.Spatial.dll-6724E7786C4AC698A01CC981B94CB50F78472DC3",
                            "SPDXRef-File--Microsoft.IdentityModel.Tokens.dll-645A8059A8308C167195C4D6E8211E72D2FD7CC5",
                            "SPDXRef-File--Microsoft.Extensions.WebEncoders.dll-CC1568453E20423C9C5CA5579E1170B36AFA2EAA",
                            "SPDXRef-File--Microsoft.Extensions.Logging.EventLog.dll-8AAD413C1DE6096827EDD7EEB8A4E6E30E8B0A38",
                            "SPDXRef-File--Microsoft.Extensions.Localization.Abstractions.dll-782FCEC9706CD5FEB61F84DF13B5FF51B136A202",
                            "SPDXRef-File--Microsoft.Extensions.FileProviders.Embedded.dll-5F386826EEFD55282E4F946A6F21D53E779F4DC8",
                            "SPDXRef-File--Microsoft.Extensions.DependencyInjection.Abstractions.dll-CC1F7C1E74A440A7B577730A094B047786772839",
                            "SPDXRef-File--Microsoft.Extensions.Configuration.dll-8DA2D2DC6B4A3429BAB296D0C72321900BB62394",
                            "SPDXRef-File--Microsoft.DiaSymReader.Native.amd64.dll-EC3CA8F8D3CD2F68F676AD831F3F736D9C64895C",
                            "SPDXRef-File--Microsoft.Build.dll-289195B3C1A2189F6A2002DFC62D2DA110030EE1",
                            "SPDXRef-File--Microsoft.Azure.WebJobs.Logging.ApplicationInsights.dll-B02495532565CB88059DCA0C6723FE62CAB4D747",
                            "SPDXRef-File--Microsoft.Azure.Storage.Common.dll-DA77F370D662453FEB7F0E8DFF2CAB3E054B19E1",
                            "SPDXRef-File--Microsoft.Azure.AppService.Middleware.Modules.dll-E62F6BA971D1D424464504838DE5F00D240741C0",
                            "SPDXRef-File--Microsoft.AspNetCore.SignalR.Core.dll-866545F779138D816C1A37E9E90C4785B3951A07",
                            "SPDXRef-File--Microsoft.AspNetCore.Server.IIS.dll-16582E69E0702ED07F5E136F931DB2B9E4CF20F0",
                            "SPDXRef-File--Microsoft.AspNetCore.Razor.Runtime.dll-87D5346820D66E956B6E798B0C26C00AD2C1B0A1",
                            "SPDXRef-File--Microsoft.AspNetCore.Mvc.Razor.dll-30E1AE8B7D5C347C25DAF055342DCA3E24747273",
                            "SPDXRef-File--Microsoft.AspNetCore.Mvc.Core.dll-BD23332F954EB1490AF703D11C5BBFF1080FBF08",
                            "SPDXRef-File--Microsoft.AspNetCore.HttpsPolicy.dll-E2DAD0590100DEFA2188E054DEB6D1C865A1B095",
                            "SPDXRef-File--Microsoft.AspNetCore.Http.Connections.Common.dll-336C30DD804262A43A16BDE3E259D0EBAA65CD17",
                            "SPDXRef-File--Microsoft.AspNetCore.Diagnostics.HealthChecks.dll-DFE94FEE6A0211992812FB7ED97F06501CE15F08",
                            "SPDXRef-File--Microsoft.AspNetCore.Cors.dll-C5B9C2952A7A40AA11DB1BC8A6296BE68C9EAE84",
                            "SPDXRef-File--Microsoft.AspNetCore.Authorization.Policy.dll-C522326B0F239B293B76CD1785E8FA6DF68BA20B",
                            "SPDXRef-File--Microsoft.AspNetCore.Antiforgery.dll-7C5411EB5B6363BDB0408AB46C90C07296154DA8",
                            "SPDXRef-File--Microsoft.AI.DependencyCollector.dll-CD8EA2D06C573D5BA991D01FFFCA40F83929F5E6",
                            "SPDXRef-File--Grpc.Core.Api.dll-C9259C7B9815C7DE4DE90C3805A6513237F7629A",
                            "SPDXRef-File--func.dll.config-C5ABD38AA29133E5985ECE8EBBAF525AC5D706AA",
                            "SPDXRef-File--createdump.exe-CE3AD3DAF096E89487493B68D14D4E4D77AACFC6",
                            "SPDXRef-File--Azure.Identity.dll-DDC345C2C5E64815F1A105A18850D0A8AFBD5223",
                            "SPDXRef-File--api-ms-win-crt-runtime-l1-1-0.dll-A704FD91E3C67108B1F02FD5E9F1223C7154A9CC",
                            "SPDXRef-File--api-ms-win-crt-environment-l1-1-0.dll-9E48D096C2E81A7D979F3C6B94315671157206A1",
                            "SPDXRef-File--api-ms-win-core-string-l1-1-0.dll-0CFC5659B23A35C987B96CABBC0D10325316385D",
                            "SPDXRef-File--api-ms-win-core-localization-l1-2-0.dll-99C32595F3EDC2C58BDB138C3384194831E901D6",
                            "SPDXRef-File--api-ms-win-core-fibers-l1-1-0.dll-5B511215EE0E347734FB727FAD6A0A959FF81BF1",
                            "SPDXRef-File--zh-Hans-Microsoft.CodeAnalysis.CSharp.resources.dll-E68D02F5CF0233CDADE495195582AD3988E2CC42",
                            "SPDXRef-File--tools-python-packapp-distlib--backport-sysconfig.cfg-1FCF8ACDE702E5E4824D95706A33A586F3D28482",
                            "SPDXRef-File--tools-python-packapp-distlib-util.py-437B5C3F8CA1A79342D9C180CE78D13E81F72279",
                            "SPDXRef-File--tools-python-packapp-distlib-locators.py-DB3A5315C1986055E2328743D8CB98176BE86E4F",
                            "SPDXRef-File--templates-projectTemplates.4.0.2848.nupkg-F076C943823AB20679E1F90C4A930CFADB99ACCE",
                            "SPDXRef-File--pt-BR-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-DDB0CFB000675DBCE994F096F5A0B4762BD15ABC",
                            "SPDXRef-File--ko-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-80855A0C41EAFE4AB7B7369AA03824D5D621F18A",
                            "SPDXRef-File--it-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-8372D8CCFA7334B0E2FF9E475C8328855F7858CD",
                            "SPDXRef-File--es-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-2D02659BC7F1B77B88F9429F99D0DED8DFF9C2D0",
                            "SPDXRef-File--cs-Microsoft.CodeAnalysis.CSharp.Scripting.resources.dll-2BF9FCA23D1FD4891853CB611003CDAF5AA48A39",
                            "SPDXRef-File--System.Xml.XmlSerializer.dll-DC9EB8A6639A51CA0FEBE632E17F68A91BBB89D2",
                            "SPDXRef-File--System.Windows.dll-3BC2B32A93F63BBEE0CB7D0AA040706999233AD8",
                            "SPDXRef-File--System.Threading.Thread.dll-D26D4FFE1CCC2F46CCDEE5246241FCB6B7351133",
                            "SPDXRef-File--System.Text.RegularExpressions.dll-8AECB0B1A9FC7FD3B07E471070771F7C10F0CE61",
                            "SPDXRef-File--System.Security.SecureString.dll-A1E7EFC59EF4D308EEF9B174BE071112D20053CD",
                            "SPDXRef-File--System.Security.Cryptography.Primitives.dll-F1C5CC889220CFF2AB57404F55991842CCB90CAA",
                            "SPDXRef-File--System.Security.AccessControl.dll-BE718D987010933441CEFCE1B2C6BAE272C02887",
                            "SPDXRef-File--System.Runtime.Intrinsics.dll-DEC33478D7BE099EEA666F64F002B46EDBC20D1D",
                            "SPDXRef-File--System.Resources.Writer.dll-C04BA0522808684B3094437955F3E31EF9A244E5",
                            "SPDXRef-File--System.Reflection.Emit.ILGeneration.dll-DD04088F970F45FB20DA3DEC48577964F8391F68",
                            "SPDXRef-File--System.Private.Xml.dll-F7C4D453DAAE1041064DE691EEC5D026FE843F12",
                            "SPDXRef-File--System.Net.WebSockets.Client.dll-8054FFB505B3C20BE508A36EAF71328547758ADC",
                            "SPDXRef-File--System.Net.Quic.dll-B9A5C2B170A345737ADE09B66705CD172E3F73B6",
                            "SPDXRef-File--System.Net.Http.Formatting.dll-12FAA6143BBBCAF2BF817C62E0D16810CD390765",
                            "SPDXRef-File--System.Linq.dll-94A7CA964D0D0D4E6123DDC59896845A6E5E26AB",
                            "SPDXRef-File--System.IO.FileSystem.Watcher.dll-235DAB0A33131C3166D06DEC4B9EC01F5A139233",
                            "SPDXRef-File--System.IO.Compression.FileSystem.dll-4F76873724D0FE4F536AF9B8E9FB0D4FF74C4DDA",
                            "SPDXRef-File--System.Formats.Asn1.dll-C98D5595450381EF49ACA5E053579840260C3447",
                            "SPDXRef-File--System.Diagnostics.Tools.dll-A35B8F8EFEC961DE52DC81AC3D634A0B29FA447F",
                            "SPDXRef-File--System.Diagnostics.DiagnosticSource.dll-EFA9F947280EBCB16FBDEC6F216403C5E8ADD986",
                            "SPDXRef-File--System.Configuration.dll-6E2C0C9519AF1FCC746BC21905E40BAC75D6AC29",
                            "SPDXRef-File--System.Collections.Specialized.dll-D7902759A141841F414BEB4299D4CE710B4F87C6",
                            "SPDXRef-File--NuGet.Versioning.dll-117D84CD8BBBE58063D2C0C2EAFB92DAE305FCEB",
                            "SPDXRef-File--NuGet.Common.dll-67E2C474068D0891358EB74C516E42041E652E3D",
                            "SPDXRef-File--mscordbi.dll-59228E924AAD08AC03BD3F716F1D8EEDB11555CA",
                            "SPDXRef-File--Microsoft.Win32.Primitives.dll-6BE8D33ABE9A0E4F92E4B51E56603E1B8527B586",
                            "SPDXRef-File--Microsoft.Net.Http.Headers.dll-4D1293C3DA5FE2EAB4B1F061DBB963630089203C",
                            "SPDXRef-File--Microsoft.IdentityModel.Abstractions.dll-1492E7170C5A67FE6E45E84017844998915FB38C",
                            "SPDXRef-File--Microsoft.Extensions.ObjectPool.dll-35C2CD372672885752177BE771E16ABB76A119DD",
                            "SPDXRef-File--Microsoft.Extensions.Logging.ApplicationInsights.dll-BAD93D3C1D57D589AEFAF71A3324FCE3E1B2D10D",
                            "SPDXRef-File--Microsoft.Extensions.Hosting.Abstractions.dll-E2317BEA93F352DE35CCB9AEF5319ABC760E1838",
                            "SPDXRef-File--Microsoft.Extensions.Diagnostics.HealthChecks.Abstractions.dll-D3885249AEC71D28BA2575491061F20055B9C533",
                            "SPDXRef-File--Microsoft.Extensions.Configuration.Ini.dll-70FC415F07E4862E73755B4136345FEC0C372899",
                            "SPDXRef-File--Microsoft.Extensions.Caching.Abstractions.dll-DD21FF418CB744F971649F03A8282EB8CDF4EBD4",
                            "SPDXRef-File--Microsoft.CodeAnalysis.CSharp.Scripting.dll-65E0430CA062ACF57390D637074824DBE99F4C0C",
                            "SPDXRef-File--Microsoft.Azure.WebJobs.Script.dll-5F66C86C433C14BD85C4CC2D6CEECC661AA849D2",
                            "SPDXRef-File--Microsoft.Azure.WebJobs.Extensions.dll-2B5C118FC9823DCC82C31F0226052AD82DE4061A",
                            "SPDXRef-File--Microsoft.Azure.AppService.Proxy.Common.dll-3F891B86FFDF26C2ADCBF15E0BD7D689C683B9E9",
                            "SPDXRef-File--Microsoft.AspNetCore.StaticFiles.dll-995C199C8356D3E2B003532042185A6C0F974E94",
                            "SPDXRef-File--Microsoft.AspNetCore.Server.Kestrel.dll-765105D581B9927D24CE97A14E5A2A8935601FB7",
                            "SPDXRef-File--Microsoft.AspNetCore.ResponseCompression.dll-65CB6A41C687EBD02046C68474E726CBEB21A030",
                            "SPDXRef-File--Microsoft.AspNetCore.Mvc.TagHelpers.dll-7AB3B975AFCE0C4DE8EEBDA9AA3CD38C205891F5",
                            "SPDXRef-File--Microsoft.AspNetCore.Mvc.dll-A05F59266AABF52606A71C0C81DADEC512E19E06",
                            "SPDXRef-File--Microsoft.AspNetCore.Localization.dll-AB539C25E1328BEB091D5A6D3B4CDDE1070B361F",
                            "SPDXRef-File--Microsoft.AspNetCore.Http.Extensions.dll-413AF1F8BBD128CFB5DA9A0C6980CFCC8B7D69C5",
                            "SPDXRef-File--Microsoft.AspNetCore.Hosting.Abstractions.dll-953B9B8D9AD672D86885A461FD08645CE99DDAA0",
                            "SPDXRef-File--Microsoft.AspNetCore.DataProtection.Abstractions.dll-F094ED323979884FE783ABC03C2B2E86C2C781D5",
                            "SPDXRef-File--Microsoft.AspNetCore.Components.Forms.dll-2A936F527274F228A2F13BDAFE0C62F25F20D12F",
                            "SPDXRef-File--Microsoft.AspNetCore.Authentication.Core.dll-E548DDE0A27179D4B6824CAE10E40B1751E16331",
                            "SPDXRef-File--Microsoft.AI.ServerTelemetryChannel.dll-07767D6651A90AE113BCA18166778E617DEFE407",
                            "SPDXRef-File--Grpc.Net.Common.dll-A560E784167B511F568EC32B3EDEBE9CDB952D6B",
                            "SPDXRef-File--func.runtimeconfig.json-A62F31CBBF4F8A295F6EE9AD18C685C9E4B7E386",
                            "SPDXRef-File--DurableTask.AzureStorage.Internal.dll-2B92CFD4DB94231CC6C6795CB4A61F5233F46606",
                            "SPDXRef-File--Azure.Storage.Common.dll-1F486FAD20C0AC1BB084A3D1152B031BB8EFA666",
                            "SPDXRef-File--api-ms-win-crt-time-l1-1-0.dll-D06AEC4008D397756EE841F0E7A435D1C05B5F07",
                            "SPDXRef-File--api-ms-win-crt-locale-l1-1-0.dll-AECEB7C071CF1BB000758B6CEEBEFEEC91AD22BD",
                            "SPDXRef-File--api-ms-win-core-sysinfo-l1-1-0.dll-B6C2FE32AE5FA1398F7AE6245C405378E32A7897",
                            "SPDXRef-File--api-ms-win-core-processenvironment-l1-1-0.dll-A26273DD41DB7B63D3A79ACF6F4F3CF0381A8F02",
                            "SPDXRef-File--api-ms-win-core-file-l2-1-0.dll-0CDDAC9AC4DB3BF10A11D4B79085EF9CB3FB84A1",
                            "SPDXRef-File--api-ms-win-core-console-l1-1-0.dll-FD96CF075A956FBC2B74E1ECC3E7958163B58832"
                          ]
                        }
                      ],
                      "externalDocumentRefs": [],
                      "relationships": [
                        {
                          "relationshipType": "DEPENDS_ON",
                          "relatedSpdxElement": "SPDXRef-Package-5CC134377D63F2B953900DD3E7C5FB9B61232E2A2DA0CF049D2BE29F41BB6008",
                          "spdxElementId": "SPDXRef-RootPackage"
                        },
                        {
                          "relationshipType": "DEPENDS_ON",
                          "relatedSpdxElement": "SPDXRef-Package-C6E55E60695547E7ED26F8E9DBAAFEF6E656CD0B66175AB630624F4E3F7EB4F8",
                          "spdxElementId": "SPDXRef-RootPackage"
                        },
                        {
                          "relationshipType": "DEPENDS_ON",
                          "relatedSpdxElement": "SPDXRef-Package-540F77C766E1C5016121614574A1CC927692671E4F94CCF1D0B37E354969C0EB",
                          "spdxElementId": "SPDXRef-RootPackage"
                        },
                        {
                          "relationshipType": "DEPENDS_ON",
                          "relatedSpdxElement": "SPDXRef-Package-42010909C1E3F063A7999907875B04F84C0BB7206D3414D946F6A1DF619AAE7F",
                          "spdxElementId": "SPDXRef-RootPackage"
                        },
                        {
                          "relationshipType": "DEPENDS_ON",
                          "relatedSpdxElement": "SPDXRef-Package-DF304070604CA4454758A684C6278D8D98E17652BCC5B38C6DBB62BEA9146E56",
                          "spdxElementId": "SPDXRef-RootPackage"
                        },
                        {
                          "relationshipType": "DESCRIBES",
                          "relatedSpdxElement": "SPDXRef-RootPackage",
                          "spdxElementId": "SPDXRef-DOCUMENT"
                        }
                      ],
                      "spdxVersion": "SPDX-2.2",
                      "dataLicense": "CC0-1.0",
                      "SPDXID": "SPDXRef-DOCUMENT",
                      "name": "Azure.Functions.Cli.min.win-x64.4.0.5530 160489",
                      "documentNamespace": "https://sbom.microsoft/1:vB_F0XdED0q5n_yQEwCaWA:kgyn5ihBn0OAEjgv541jlg/11:160489/OMUh2J9jBUKE05XRQcuc4w",
                      "creationInfo": {
                        "created": "2024-01-29T19:02:01Z",
                        "creators": [
                          "Organization: Microsoft",
                          "Tool: Microsoft.SBOMTool-2.1.31"
                        ]
                      },
                      "documentDescribes": [
                        "SPDXRef-RootPackage"
                      ]
                    }
                    """;

                var jsonUtf8Bytes = Encoding.UTF8.GetBytes(json);
                var reader = new Utf8JsonReader(jsonUtf8Bytes, options);

                while (reader.Read())
                {
                    Console.Write(reader.TokenType);

                    switch (reader.TokenType)
                    {
                        case JsonTokenType.PropertyName:
                        case JsonTokenType.String:
                        {
                            string? text = reader.GetString();
                            Console.Write(" ");
                            Console.Write(text);
                            break;
                        }

                        case JsonTokenType.Number:
                        {
                            int intValue = reader.GetInt32();
                            Console.Write(" ");
                            Console.Write(intValue);
                            break;
                        }

                        // Other token types elided for brevity
                    }
                    Console.WriteLine();
                }
            }


#if false
            {
                var options = new JsonWriterOptions
                {
                    Indented = true,
                    SkipValidation = false
                };

                using var stream = new MemoryStream();
                using var writer = new Utf8JsonWriter(stream, options);

                writer.WriteStartObject();
                writer.WriteNumber("temp", 26);
                writer.WritePropertyName("dsds");
                writer.WriteRawValue("[" + '"' + DateTimeOffset.UtcNow.ToString("yyyy-MM-dd HH:mm:ss") + '"' + "]", false);
                writer.WritePropertyName("HGKJGH");
                writer.WriteStartArray();
                writer.WriteEndArray();
                writer.WriteEndObject();
                writer.Flush();

                string json = Encoding.UTF8.GetString(stream.ToArray());
                Console.WriteLine(json);
            }

            {
                var options = new JsonWriterOptions
                {
                    Indented = true,
                    SkipValidation = false
                };

                using var stream = new MemoryStream();
                using var writer = new Utf8JsonWriter(stream, options);

                writer.WriteStartArray();

                writer.WriteStartObject();
                writer.WritePropertyName("Name");
                writer.WriteStringValue("Jack");
                writer.WritePropertyName("Age");
                writer.WriteNumberValue(18);
                writer.WritePropertyName("Gender");
                writer.WriteBooleanValue(true);
                writer.WritePropertyName("Mail");
                writer.WriteNullValue();
                writer.WriteEndObject();

                writer.WriteStartObject();
                writer.WritePropertyName("Name");
                writer.WriteStringValue("Mary");
                writer.WritePropertyName("Age");
                writer.WriteNumberValue(17);
                writer.WritePropertyName("Gender");
                writer.WriteBooleanValue(false);
                writer.WritePropertyName("Mail");
                writer.WriteNullValue();
                writer.WriteEndObject();
                writer.WriteEndArray();

                writer.Flush();
                string json = Encoding.UTF8.GetString(stream.ToArray());
            }

            {
                var options = new JsonWriterOptions
                {
                    Indented = true,
                    SkipValidation = false
                };

                using var stream = new MemoryStream();
                using var writer = new Utf8JsonWriter(stream, options);

                writer.WriteStartObject();
                writer.WritePropertyName("Name");
                writer.WriteStringValue("Jack");
                writer.WritePropertyName("Skills");
                writer.WriteStartArray();
                writer.WriteStringValue("C#");
                writer.WriteStringValue("Lua");
                writer.WriteEndArray();
                writer.WriteEndObject();

                writer.Flush();
                string json = Encoding.UTF8.GetString(stream.ToArray());
            }

            // Convert Writer to JsonString
            {
                var stream = new MemoryStream();
                Utf8JsonWriter writer = new Utf8JsonWriter(stream);
                // Write sth...
                writer.Flush();
                string json = Encoding.UTF8.GetString(stream.ToArray());
                Console.WriteLine(json);
            }

            //writer.WritePropertyName("Hi");
            //writer.WriteRawValue("1");

            {
                using (var stream = new MemoryStream())
                {
                    using (var writer = new Utf8JsonWriter(stream))
                    {
                        writer.WriteStartArray();
                        writer.WriteStringValue("Hello");
                        writer.WriteStringValue("World");
                        //writer.WriteEndArray();
                        writer.Flush();
                        string json = Encoding.UTF8.GetString(stream.ToArray());
                    }
                }
            } 
#endif
        }
    }
}