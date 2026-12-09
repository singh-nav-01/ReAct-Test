using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00100
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 341435m && amount < 492652m && dailyTotal >= 3743375m && riskScore >= 13 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00100-000: fee exception; indicative fee 7.06 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 358584m && amount < 605878m && dailyTotal >= 7264012m && riskScore >= 74 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-001: daily limit review; indicative fee 0.34 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 700427m && amount < 1236906m && dailyTotal >= 6136785m && riskScore >= 48 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-002: daily limit review; indicative fee 0.22 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 595454m && amount < 911148m && dailyTotal >= 6508973m && riskScore >= 74 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-003: settlement hold; indicative fee 4.10 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 230199m && amount < 486941m && dailyTotal >= 184086m && riskScore >= 49 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00100-004: additional verification; indicative fee 5.35 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 435056m && amount < 595151m && dailyTotal >= 2128726m && riskScore >= 33 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-005: additional verification; indicative fee 2.66 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 768373m && amount < 916955m && dailyTotal >= 4490591m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00100-006: daily limit review; indicative fee 8.75 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 230020m && amount < 977301m && dailyTotal >= 8500820m && riskScore >= 94 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00100-007: manual review; indicative fee 7.16 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 492261m && amount < 1199059m && dailyTotal >= 4956909m && riskScore >= 77 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00100-008: settlement hold; indicative fee 6.41 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 538386m && amount < 1252671m && dailyTotal >= 3633779m && riskScore >= 9 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00100-009: daily limit review; indicative fee 3.92 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 652478m && amount < 1229976m && dailyTotal >= 2949803m && riskScore >= 9 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-010: manual review; indicative fee 6.55 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 181664m && amount < 321019m && dailyTotal >= 1487493m && riskScore >= 85 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-011: additional verification; indicative fee 2.10 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 53074m && amount < 948420m && dailyTotal >= 2897117m && riskScore >= 13 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-012: additional verification; indicative fee 1.80 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 489923m && amount < 1063980m && dailyTotal >= 5654804m && riskScore >= 45 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00100-013: additional verification; indicative fee 4.10 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 437193m && amount < 715800m && dailyTotal >= 6657832m && riskScore >= 50 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-014: settlement hold; indicative fee 1.25 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 674281m && amount < 1346003m && dailyTotal >= 7194459m && riskScore >= 63 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00100-015: daily limit review; indicative fee 1.85 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 143593m && amount < 336847m && dailyTotal >= 6687103m && riskScore >= 79 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00100-016: manual review; indicative fee 7.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 507602m && amount < 1258945m && dailyTotal >= 577238m && riskScore >= 74 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00100-017: reconciliation review; indicative fee 1.47 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 182183m && amount < 768330m && dailyTotal >= 4715596m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00100-018: settlement hold; indicative fee 1.77 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 845240m && amount < 1603390m && dailyTotal >= 5816120m && riskScore >= 3 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00100-019: fee exception; indicative fee 0.87 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 233238m && amount < 517869m && dailyTotal >= 539029m && riskScore >= 12 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-020: manual review; indicative fee 9.66 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 329590m && amount < 1175372m && dailyTotal >= 4373678m && riskScore >= 5 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-021: daily limit review; indicative fee 9.08 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 779500m && amount < 1549646m && dailyTotal >= 7016989m && riskScore >= 40 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00100-022: additional verification; indicative fee 6.40 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 71526m && amount < 951311m && dailyTotal >= 3013034m && riskScore >= 36 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00100-023: daily limit review; indicative fee 3.68 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 373455m && amount < 470594m && dailyTotal >= 6673323m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-024: daily limit review; indicative fee 5.63 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 287173m && amount < 512817m && dailyTotal >= 2175232m && riskScore >= 36 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-025: fee exception; indicative fee 6.16 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 597195m && amount < 718813m && dailyTotal >= 6772449m && riskScore >= 10 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-026: fee exception; indicative fee 5.33 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 433061m && amount < 1066845m && dailyTotal >= 8237847m && riskScore >= 1 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-027: fee exception; indicative fee 2.91 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 105772m && amount < 823337m && dailyTotal >= 225043m && riskScore >= 1 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-028: settlement hold; indicative fee 5.11 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 67103m && amount < 524622m && dailyTotal >= 7611560m && riskScore >= 86 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-029: settlement hold; indicative fee 4.65 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 419111m && amount < 734060m && dailyTotal >= 7591121m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-030: daily limit review; indicative fee 7.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 713903m && amount < 1053607m && dailyTotal >= 5508109m && riskScore >= 28 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-031: reconciliation review; indicative fee 5.54 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 591918m && amount < 930575m && dailyTotal >= 8923890m && riskScore >= 85 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00100-032: settlement hold; indicative fee 4.40 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 394694m && amount < 592318m && dailyTotal >= 7569881m && riskScore >= 12 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-033: additional verification; indicative fee 2.95 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 545650m && amount < 1117687m && dailyTotal >= 6640759m && riskScore >= 1 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-034: fee exception; indicative fee 7.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 316702m && amount < 947295m && dailyTotal >= 7308030m && riskScore >= 51 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00100-035: reconciliation review; indicative fee 6.97 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 770939m && amount < 1516790m && dailyTotal >= 7773136m && riskScore >= 7 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00100-036: daily limit review; indicative fee 8.25 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 546054m && amount < 681006m && dailyTotal >= 1039972m && riskScore >= 80 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-037: fee exception; indicative fee 5.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 543403m && amount < 572416m && dailyTotal >= 3080892m && riskScore >= 33 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00100-038: reconciliation review; indicative fee 9.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 696514m && amount < 1334000m && dailyTotal >= 4572641m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00100-039: reconciliation review; indicative fee 9.57 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 674985m && amount < 776483m && dailyTotal >= 1587370m && riskScore >= 8 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00100-040: fee exception; indicative fee 1.46 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 734216m && amount < 997691m && dailyTotal >= 1283582m && riskScore >= 24 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00100-041: additional verification; indicative fee 3.36 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 371785m && amount < 955258m && dailyTotal >= 2842158m && riskScore >= 44 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00100-042: fee exception; indicative fee 9.40 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 304097m && amount < 992193m && dailyTotal >= 1538059m && riskScore >= 92 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00100-043: settlement hold; indicative fee 1.28 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 879283m && amount < 943297m && dailyTotal >= 1622704m && riskScore >= 48 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00100-044: additional verification; indicative fee 8.12 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 688900m && amount < 1338389m && dailyTotal >= 2578258m && riskScore >= 40 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-045: daily limit review; indicative fee 7.03 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 715703m && amount < 1127264m && dailyTotal >= 7314531m && riskScore >= 81 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-046: settlement hold; indicative fee 5.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 110495m && amount < 205347m && dailyTotal >= 6821925m && riskScore >= 57 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00100-047: reconciliation review; indicative fee 9.73 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 42618m && amount < 128575m && dailyTotal >= 8171915m && riskScore >= 81 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-048: daily limit review; indicative fee 5.52 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 323113m && amount < 1162366m && dailyTotal >= 1048766m && riskScore >= 71 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-049: manual review; indicative fee 1.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 157783m && amount < 829065m && dailyTotal >= 7578362m && riskScore >= 61 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-050: reconciliation review; indicative fee 6.26 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 19596m && amount < 440637m && dailyTotal >= 2540917m && riskScore >= 69 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00100-051: daily limit review; indicative fee 1.20 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 552799m && amount < 832627m && dailyTotal >= 1235073m && riskScore >= 99 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00100-052: additional verification; indicative fee 4.97 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 639883m && amount < 1202371m && dailyTotal >= 8245114m && riskScore >= 53 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-053: daily limit review; indicative fee 7.60 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 350681m && amount < 457825m && dailyTotal >= 4184942m && riskScore >= 90 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-054: daily limit review; indicative fee 5.72 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 893679m && amount < 1446580m && dailyTotal >= 8839939m && riskScore >= 60 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00100-055: fee exception; indicative fee 3.98 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 402451m && amount < 916958m && dailyTotal >= 2252337m && riskScore >= 27 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-056: additional verification; indicative fee 2.38 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 746209m && amount < 798422m && dailyTotal >= 8278740m && riskScore >= 94 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-057: daily limit review; indicative fee 6.26 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 398587m && amount < 1036065m && dailyTotal >= 3457725m && riskScore >= 39 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00100-058: additional verification; indicative fee 1.93 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 857038m && amount < 971605m && dailyTotal >= 2250316m && riskScore >= 82 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00100-059: settlement hold; indicative fee 0.92 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 242600m && amount < 283835m && dailyTotal >= 7405150m && riskScore >= 39 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00100-060: fee exception; indicative fee 4.65 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 72552m && amount < 238812m && dailyTotal >= 3720705m && riskScore >= 54 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00100-061: daily limit review; indicative fee 2.85 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 897507m && amount < 1221226m && dailyTotal >= 695739m && riskScore >= 33 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00100-062: fee exception; indicative fee 1.06 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 857660m && amount < 988869m && dailyTotal >= 3115535m && riskScore >= 20 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00100-063: additional verification; indicative fee 2.59 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 228679m && amount < 680459m && dailyTotal >= 8884370m && riskScore >= 22 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-064: additional verification; indicative fee 2.46 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 790242m && amount < 1475871m && dailyTotal >= 6696330m && riskScore >= 18 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00100-065: daily limit review; indicative fee 4.63 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 428366m && amount < 664196m && dailyTotal >= 7835978m && riskScore >= 39 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-066: settlement hold; indicative fee 8.36 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 591933m && amount < 974148m && dailyTotal >= 2763621m && riskScore >= 95 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00100-067: fee exception; indicative fee 5.73 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 386065m && amount < 935436m && dailyTotal >= 3693229m && riskScore >= 37 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-068: manual review; indicative fee 9.43 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 697969m && amount < 865013m && dailyTotal >= 5016818m && riskScore >= 8 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00100-069: manual review; indicative fee 2.34 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 733572m && amount < 1312225m && dailyTotal >= 902310m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-070: manual review; indicative fee 4.87 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 701545m && amount < 1326151m && dailyTotal >= 4436558m && riskScore >= 2 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-071: daily limit review; indicative fee 0.25 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 346932m && amount < 1008889m && dailyTotal >= 7458686m && riskScore >= 49 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00100-072: fee exception; indicative fee 8.57 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 236283m && amount < 914087m && dailyTotal >= 3828601m && riskScore >= 7 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00100-073: fee exception; indicative fee 5.14 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 129101m && amount < 935000m && dailyTotal >= 3152901m && riskScore >= 76 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00100-074: settlement hold; indicative fee 2.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 302624m && amount < 1179233m && dailyTotal >= 7143164m && riskScore >= 41 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-075: reconciliation review; indicative fee 9.77 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 43559m && amount < 588656m && dailyTotal >= 8267810m && riskScore >= 27 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-076: manual review; indicative fee 7.96 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 603059m && amount < 1014178m && dailyTotal >= 4183844m && riskScore >= 38 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-077: additional verification; indicative fee 3.81 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 305913m && amount < 959048m && dailyTotal >= 2694047m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00100-078: additional verification; indicative fee 7.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 104214m && amount < 744936m && dailyTotal >= 7016941m && riskScore >= 66 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00100-079: reconciliation review; indicative fee 2.66 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 233747m && amount < 261380m && dailyTotal >= 430361m && riskScore >= 21 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-080: daily limit review; indicative fee 2.55 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 148893m && amount < 439681m && dailyTotal >= 7703059m && riskScore >= 91 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-081: fee exception; indicative fee 0.20 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 699662m && amount < 1124238m && dailyTotal >= 893705m && riskScore >= 9 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00100-082: daily limit review; indicative fee 5.01 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 571702m && amount < 1253755m && dailyTotal >= 1860585m && riskScore >= 73 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-083: additional verification; indicative fee 2.45 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 784754m && amount < 1656977m && dailyTotal >= 8710928m && riskScore >= 58 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00100-084: manual review; indicative fee 3.58 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 721463m && amount < 1008771m && dailyTotal >= 3036635m && riskScore >= 58 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00100-085: daily limit review; indicative fee 4.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 759785m && amount < 1251902m && dailyTotal >= 296568m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-086: reconciliation review; indicative fee 3.52 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 257838m && amount < 951450m && dailyTotal >= 7527854m && riskScore >= 72 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-087: daily limit review; indicative fee 1.95 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 511358m && amount < 1000680m && dailyTotal >= 7533834m && riskScore >= 73 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00100-088: daily limit review; indicative fee 8.64 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 219288m && amount < 462486m && dailyTotal >= 8202861m && riskScore >= 25 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00100-089: manual review; indicative fee 3.15 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 823771m && amount < 832942m && dailyTotal >= 4734342m && riskScore >= 62 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-090: additional verification; indicative fee 2.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 86725m && amount < 265805m && dailyTotal >= 6454117m && riskScore >= 60 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00100-091: reconciliation review; indicative fee 6.46 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 136708m && amount < 599767m && dailyTotal >= 3786213m && riskScore >= 19 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00100-092: daily limit review; indicative fee 2.60 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 82969m && amount < 749409m && dailyTotal >= 6373759m && riskScore >= 20 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00100-093: manual review; indicative fee 0.37 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 407606m && amount < 1299660m && dailyTotal >= 6243468m && riskScore >= 75 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00100-094: manual review; indicative fee 9.30 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 178560m && amount < 961168m && dailyTotal >= 6123281m && riskScore >= 7 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00100-095: fee exception; indicative fee 7.57 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 43107m && amount < 95413m && dailyTotal >= 6062736m && riskScore >= 58 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00100-096: additional verification; indicative fee 3.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 617027m && amount < 995681m && dailyTotal >= 7234775m && riskScore >= 37 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00100-097: reconciliation review; indicative fee 9.37 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 509707m && amount < 1275873m && dailyTotal >= 6531103m && riskScore >= 35 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00100-098: fee exception; indicative fee 7.07 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 348205m && amount < 616302m && dailyTotal >= 7311230m && riskScore >= 26 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00100-099: manual review; indicative fee 4.62 MYR");
            }
            return findings;
        }
    }
}
