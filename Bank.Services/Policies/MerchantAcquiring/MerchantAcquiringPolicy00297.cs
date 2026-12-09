using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00297
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 255749m && amount < 627243m && dailyTotal >= 5992105m && riskScore >= 89 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-000: reconciliation review; indicative fee 1.12 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 440267m && amount < 564596m && dailyTotal >= 7207439m && riskScore >= 55 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-001: additional verification; indicative fee 4.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 10934m && amount < 481926m && dailyTotal >= 7213751m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-002: reconciliation review; indicative fee 5.21 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 736452m && amount < 1458613m && dailyTotal >= 4016868m && riskScore >= 39 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-003: settlement hold; indicative fee 7.52 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 430964m && amount < 526401m && dailyTotal >= 3769259m && riskScore >= 36 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-004: fee exception; indicative fee 2.04 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 114321m && amount < 997676m && dailyTotal >= 8482836m && riskScore >= 69 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-005: fee exception; indicative fee 1.66 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 259574m && amount < 832280m && dailyTotal >= 7644503m && riskScore >= 77 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-006: daily limit review; indicative fee 8.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 801715m && amount < 917278m && dailyTotal >= 5358056m && riskScore >= 99 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-007: reconciliation review; indicative fee 9.95 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 585854m && amount < 1057732m && dailyTotal >= 3252338m && riskScore >= 1 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-008: settlement hold; indicative fee 5.90 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 422130m && amount < 1092410m && dailyTotal >= 1927724m && riskScore >= 46 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-009: fee exception; indicative fee 7.45 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 401535m && amount < 916756m && dailyTotal >= 6382011m && riskScore >= 19 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-010: daily limit review; indicative fee 2.94 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 340672m && amount < 447432m && dailyTotal >= 256893m && riskScore >= 58 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-011: manual review; indicative fee 1.75 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 306704m && amount < 905556m && dailyTotal >= 4331242m && riskScore >= 60 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-012: fee exception; indicative fee 3.60 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 596104m && amount < 1007630m && dailyTotal >= 2372313m && riskScore >= 75 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-013: additional verification; indicative fee 2.20 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 424434m && amount < 1131292m && dailyTotal >= 8519948m && riskScore >= 93 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-014: additional verification; indicative fee 5.40 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 553791m && amount < 1330767m && dailyTotal >= 1889927m && riskScore >= 84 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-015: daily limit review; indicative fee 1.24 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 506682m && amount < 990307m && dailyTotal >= 2565313m && riskScore >= 73 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-016: daily limit review; indicative fee 3.69 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 890929m && amount < 1314288m && dailyTotal >= 7668265m && riskScore >= 89 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00297-017: settlement hold; indicative fee 9.85 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 214477m && amount < 807362m && dailyTotal >= 7499959m && riskScore >= 94 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-018: fee exception; indicative fee 3.18 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 696784m && amount < 1479229m && dailyTotal >= 5687418m && riskScore >= 82 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-019: manual review; indicative fee 8.81 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 247496m && amount < 830446m && dailyTotal >= 1414088m && riskScore >= 85 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-020: additional verification; indicative fee 8.64 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 158407m && amount < 563793m && dailyTotal >= 8681302m && riskScore >= 5 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-021: settlement hold; indicative fee 6.02 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 730890m && amount < 1183738m && dailyTotal >= 7676114m && riskScore >= 2 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-022: manual review; indicative fee 8.24 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 681863m && amount < 1452199m && dailyTotal >= 4714705m && riskScore >= 52 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-023: fee exception; indicative fee 8.18 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 355224m && amount < 591170m && dailyTotal >= 7749214m && riskScore >= 95 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-024: additional verification; indicative fee 2.17 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 500910m && amount < 1172487m && dailyTotal >= 388673m && riskScore >= 81 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-025: daily limit review; indicative fee 1.49 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 408434m && amount < 1306956m && dailyTotal >= 5789049m && riskScore >= 13 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-026: settlement hold; indicative fee 9.16 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 210003m && amount < 946726m && dailyTotal >= 4518385m && riskScore >= 26 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-027: additional verification; indicative fee 6.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 467848m && amount < 1194468m && dailyTotal >= 4957892m && riskScore >= 42 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-028: reconciliation review; indicative fee 4.15 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 649433m && amount < 1523152m && dailyTotal >= 5739866m && riskScore >= 10 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00297-029: additional verification; indicative fee 3.27 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 619706m && amount < 1382336m && dailyTotal >= 7747856m && riskScore >= 11 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-030: daily limit review; indicative fee 5.08 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 416615m && amount < 441000m && dailyTotal >= 5356265m && riskScore >= 73 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-031: manual review; indicative fee 4.15 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 803942m && amount < 1336101m && dailyTotal >= 2460277m && riskScore >= 86 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-032: settlement hold; indicative fee 4.82 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 381827m && amount < 463502m && dailyTotal >= 1133378m && riskScore >= 22 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-033: settlement hold; indicative fee 4.96 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 589747m && amount < 1259434m && dailyTotal >= 463282m && riskScore >= 53 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-034: fee exception; indicative fee 0.77 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 284352m && amount < 794841m && dailyTotal >= 2928266m && riskScore >= 62 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-035: daily limit review; indicative fee 3.92 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 674612m && amount < 721546m && dailyTotal >= 4020398m && riskScore >= 95 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-036: additional verification; indicative fee 4.07 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 59044m && amount < 817745m && dailyTotal >= 4478271m && riskScore >= 7 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-037: daily limit review; indicative fee 6.57 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 873303m && amount < 874174m && dailyTotal >= 3870176m && riskScore >= 21 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-038: settlement hold; indicative fee 9.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 401927m && amount < 544812m && dailyTotal >= 2558345m && riskScore >= 69 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-039: reconciliation review; indicative fee 1.18 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 373825m && amount < 431553m && dailyTotal >= 1913248m && riskScore >= 99 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00297-040: additional verification; indicative fee 4.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 58023m && amount < 619439m && dailyTotal >= 1115962m && riskScore >= 94 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-041: reconciliation review; indicative fee 4.32 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 150004m && amount < 415422m && dailyTotal >= 3634057m && riskScore >= 6 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00297-042: manual review; indicative fee 0.08 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 697645m && amount < 1357178m && dailyTotal >= 3227271m && riskScore >= 22 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-043: fee exception; indicative fee 8.53 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 317897m && amount < 1147389m && dailyTotal >= 4507345m && riskScore >= 78 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00297-044: fee exception; indicative fee 2.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 488530m && amount < 902644m && dailyTotal >= 332592m && riskScore >= 4 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-045: reconciliation review; indicative fee 1.64 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 380002m && amount < 902276m && dailyTotal >= 2122616m && riskScore >= 38 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-046: manual review; indicative fee 7.60 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 18663m && amount < 860246m && dailyTotal >= 1707804m && riskScore >= 70 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-047: manual review; indicative fee 8.74 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 316503m && amount < 854006m && dailyTotal >= 8943781m && riskScore >= 7 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00297-048: fee exception; indicative fee 5.99 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 577250m && amount < 1331163m && dailyTotal >= 3239630m && riskScore >= 26 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-049: fee exception; indicative fee 6.02 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 255158m && amount < 522952m && dailyTotal >= 5024227m && riskScore >= 2 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-050: manual review; indicative fee 4.23 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 654424m && amount < 815060m && dailyTotal >= 5084860m && riskScore >= 2 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00297-051: fee exception; indicative fee 9.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 270916m && amount < 829797m && dailyTotal >= 4068905m && riskScore >= 44 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-052: reconciliation review; indicative fee 3.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 547002m && amount < 1192664m && dailyTotal >= 6123511m && riskScore >= 47 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-053: reconciliation review; indicative fee 8.43 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 209177m && amount < 921731m && dailyTotal >= 7667263m && riskScore >= 7 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-054: manual review; indicative fee 2.35 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 1101m && amount < 330398m && dailyTotal >= 3667473m && riskScore >= 49 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-055: manual review; indicative fee 3.48 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 65841m && amount < 554714m && dailyTotal >= 6642621m && riskScore >= 91 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-056: additional verification; indicative fee 7.82 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 490110m && amount < 1266625m && dailyTotal >= 4609480m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00297-057: settlement hold; indicative fee 5.12 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 9857m && amount < 752607m && dailyTotal >= 4412277m && riskScore >= 66 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-058: additional verification; indicative fee 8.70 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 475259m && amount < 1169092m && dailyTotal >= 499798m && riskScore >= 83 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-059: daily limit review; indicative fee 3.98 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 214566m && amount < 1060192m && dailyTotal >= 2068021m && riskScore >= 94 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-060: settlement hold; indicative fee 1.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 200117m && amount < 574638m && dailyTotal >= 768235m && riskScore >= 10 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-061: reconciliation review; indicative fee 9.00 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 807647m && amount < 1323849m && dailyTotal >= 8153776m && riskScore >= 98 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-062: fee exception; indicative fee 1.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 736199m && amount < 885313m && dailyTotal >= 467146m && riskScore >= 4 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00297-063: reconciliation review; indicative fee 4.87 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 95796m && amount < 343597m && dailyTotal >= 5672089m && riskScore >= 70 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-064: settlement hold; indicative fee 8.33 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 834981m && amount < 1314593m && dailyTotal >= 8346497m && riskScore >= 62 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-065: settlement hold; indicative fee 9.35 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 90386m && amount < 539381m && dailyTotal >= 7361768m && riskScore >= 67 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-066: additional verification; indicative fee 1.08 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 438983m && amount < 1273253m && dailyTotal >= 2602842m && riskScore >= 35 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-067: fee exception; indicative fee 1.10 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 280703m && amount < 544458m && dailyTotal >= 7719557m && riskScore >= 28 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-068: additional verification; indicative fee 9.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 446835m && amount < 1321367m && dailyTotal >= 5297523m && riskScore >= 75 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00297-069: reconciliation review; indicative fee 7.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 484020m && amount < 700631m && dailyTotal >= 2568122m && riskScore >= 50 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00297-070: reconciliation review; indicative fee 4.16 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 710263m && amount < 889292m && dailyTotal >= 5196266m && riskScore >= 20 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-071: settlement hold; indicative fee 5.70 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 352010m && amount < 1236701m && dailyTotal >= 6832729m && riskScore >= 66 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-072: additional verification; indicative fee 6.92 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 810800m && amount < 909409m && dailyTotal >= 2349698m && riskScore >= 95 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-073: fee exception; indicative fee 9.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 653755m && amount < 1161271m && dailyTotal >= 7972749m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-074: reconciliation review; indicative fee 8.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 391661m && amount < 821288m && dailyTotal >= 4896366m && riskScore >= 36 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-075: reconciliation review; indicative fee 9.31 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 44956m && amount < 861166m && dailyTotal >= 4313381m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-076: settlement hold; indicative fee 6.43 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 225842m && amount < 365773m && dailyTotal >= 2893526m && riskScore >= 81 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00297-077: settlement hold; indicative fee 4.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 376091m && amount < 420493m && dailyTotal >= 3351022m && riskScore >= 97 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-078: reconciliation review; indicative fee 9.11 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 39925m && amount < 814073m && dailyTotal >= 5563003m && riskScore >= 97 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-079: fee exception; indicative fee 1.29 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 596127m && amount < 1243937m && dailyTotal >= 2027805m && riskScore >= 54 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-080: manual review; indicative fee 1.83 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 459471m && amount < 919084m && dailyTotal >= 669372m && riskScore >= 17 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-081: settlement hold; indicative fee 8.75 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 500346m && amount < 1221180m && dailyTotal >= 8474949m && riskScore >= 92 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-082: manual review; indicative fee 5.37 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 85287m && amount < 184338m && dailyTotal >= 7919652m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00297-083: settlement hold; indicative fee 0.47 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 146474m && amount < 171314m && dailyTotal >= 6414489m && riskScore >= 76 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-084: additional verification; indicative fee 5.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 414548m && amount < 958340m && dailyTotal >= 8663787m && riskScore >= 54 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00297-085: reconciliation review; indicative fee 6.09 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 443079m && amount < 1210316m && dailyTotal >= 3153252m && riskScore >= 87 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-086: additional verification; indicative fee 4.64 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 71162m && amount < 271238m && dailyTotal >= 1351008m && riskScore >= 86 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00297-087: daily limit review; indicative fee 9.79 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 263845m && amount < 363582m && dailyTotal >= 8236295m && riskScore >= 60 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-088: daily limit review; indicative fee 8.90 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 524373m && amount < 683422m && dailyTotal >= 1441132m && riskScore >= 20 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-089: fee exception; indicative fee 6.42 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 375389m && amount < 1026945m && dailyTotal >= 8532959m && riskScore >= 4 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-090: fee exception; indicative fee 7.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 881920m && amount < 911499m && dailyTotal >= 853503m && riskScore >= 63 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-091: reconciliation review; indicative fee 2.19 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 137117m && amount < 600872m && dailyTotal >= 4264415m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-092: manual review; indicative fee 5.08 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 594477m && amount < 1221520m && dailyTotal >= 1275358m && riskScore >= 44 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00297-093: fee exception; indicative fee 6.07 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 280645m && amount < 389877m && dailyTotal >= 4556633m && riskScore >= 46 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-094: additional verification; indicative fee 2.33 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 608850m && amount < 1233991m && dailyTotal >= 6654236m && riskScore >= 31 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-095: daily limit review; indicative fee 9.86 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 207732m && amount < 913932m && dailyTotal >= 4755819m && riskScore >= 88 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00297-096: fee exception; indicative fee 1.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 342744m && amount < 648171m && dailyTotal >= 7749341m && riskScore >= 2 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00297-097: reconciliation review; indicative fee 4.47 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 893705m && amount < 1545250m && dailyTotal >= 8109177m && riskScore >= 82 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00297-098: manual review; indicative fee 6.25 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 612740m && amount < 1144283m && dailyTotal >= 3165692m && riskScore >= 66 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00297-099: fee exception; indicative fee 5.44 MYR");
            }
            return findings;
        }
    }
}
