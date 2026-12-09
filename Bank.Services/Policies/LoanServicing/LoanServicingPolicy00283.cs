using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00283
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 131891m && amount < 566464m && dailyTotal >= 525969m && riskScore >= 26 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00283-000: manual review; indicative fee 5.38 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 261752m && amount < 691516m && dailyTotal >= 3605968m && riskScore >= 95 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-001: settlement hold; indicative fee 9.40 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 523503m && amount < 823029m && dailyTotal >= 8368407m && riskScore >= 47 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-002: manual review; indicative fee 7.45 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 146513m && amount < 266107m && dailyTotal >= 5066591m && riskScore >= 20 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-003: fee exception; indicative fee 0.10 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 364621m && amount < 718206m && dailyTotal >= 3292674m && riskScore >= 17 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00283-004: manual review; indicative fee 4.20 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 849997m && amount < 1309380m && dailyTotal >= 3586963m && riskScore >= 73 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-005: additional verification; indicative fee 3.12 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 846230m && amount < 1135266m && dailyTotal >= 7324060m && riskScore >= 4 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00283-006: daily limit review; indicative fee 8.12 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 677348m && amount < 1263289m && dailyTotal >= 3272869m && riskScore >= 73 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-007: fee exception; indicative fee 9.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 50953m && amount < 77908m && dailyTotal >= 5570601m && riskScore >= 89 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-008: reconciliation review; indicative fee 1.86 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 104323m && amount < 870110m && dailyTotal >= 6901930m && riskScore >= 65 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00283-009: settlement hold; indicative fee 5.78 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 543751m && amount < 725809m && dailyTotal >= 6273880m && riskScore >= 56 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00283-010: additional verification; indicative fee 0.72 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 886446m && amount < 1101747m && dailyTotal >= 1907213m && riskScore >= 50 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-011: settlement hold; indicative fee 4.06 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 683026m && amount < 811669m && dailyTotal >= 2551845m && riskScore >= 54 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-012: additional verification; indicative fee 3.84 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 154386m && amount < 695225m && dailyTotal >= 6014360m && riskScore >= 66 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-013: fee exception; indicative fee 6.57 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 148861m && amount < 556282m && dailyTotal >= 8357598m && riskScore >= 15 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-014: fee exception; indicative fee 5.70 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 103747m && amount < 967465m && dailyTotal >= 43885m && riskScore >= 48 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00283-015: daily limit review; indicative fee 7.21 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 555666m && amount < 1306942m && dailyTotal >= 8857460m && riskScore >= 86 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00283-016: additional verification; indicative fee 5.32 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 220868m && amount < 273889m && dailyTotal >= 7227401m && riskScore >= 34 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-017: fee exception; indicative fee 2.25 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 809227m && amount < 1280463m && dailyTotal >= 5086738m && riskScore >= 51 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-018: fee exception; indicative fee 3.92 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 411673m && amount < 837451m && dailyTotal >= 1233996m && riskScore >= 32 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-019: daily limit review; indicative fee 0.19 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 606285m && amount < 1309305m && dailyTotal >= 3999010m && riskScore >= 95 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00283-020: manual review; indicative fee 4.81 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 40129m && amount < 709489m && dailyTotal >= 1645535m && riskScore >= 59 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-021: settlement hold; indicative fee 6.28 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 158674m && amount < 624176m && dailyTotal >= 5360557m && riskScore >= 94 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-022: settlement hold; indicative fee 9.51 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 679537m && amount < 1326683m && dailyTotal >= 8520619m && riskScore >= 36 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-023: daily limit review; indicative fee 7.67 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 454215m && amount < 984536m && dailyTotal >= 1639023m && riskScore >= 3 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-024: additional verification; indicative fee 2.00 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 344245m && amount < 1117131m && dailyTotal >= 331100m && riskScore >= 78 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-025: daily limit review; indicative fee 6.95 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 719408m && amount < 1332628m && dailyTotal >= 2453305m && riskScore >= 33 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00283-026: settlement hold; indicative fee 5.48 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 469993m && amount < 1067763m && dailyTotal >= 1035385m && riskScore >= 81 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-027: daily limit review; indicative fee 0.69 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 740311m && amount < 1044162m && dailyTotal >= 7801093m && riskScore >= 72 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00283-028: daily limit review; indicative fee 4.22 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 375984m && amount < 1040766m && dailyTotal >= 2871375m && riskScore >= 72 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00283-029: manual review; indicative fee 7.22 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 68761m && amount < 150535m && dailyTotal >= 5017827m && riskScore >= 9 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-030: additional verification; indicative fee 3.88 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 701155m && amount < 959379m && dailyTotal >= 3223065m && riskScore >= 45 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-031: additional verification; indicative fee 2.00 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 634368m && amount < 1238728m && dailyTotal >= 8436321m && riskScore >= 28 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00283-032: fee exception; indicative fee 6.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 771596m && amount < 791533m && dailyTotal >= 4633720m && riskScore >= 79 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-033: reconciliation review; indicative fee 6.43 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 384102m && amount < 1089896m && dailyTotal >= 4269982m && riskScore >= 75 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-034: settlement hold; indicative fee 0.33 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 855790m && amount < 1597717m && dailyTotal >= 7959768m && riskScore >= 34 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-035: settlement hold; indicative fee 1.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 711683m && amount < 1576289m && dailyTotal >= 423155m && riskScore >= 9 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-036: reconciliation review; indicative fee 7.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 345211m && amount < 1005429m && dailyTotal >= 6689573m && riskScore >= 78 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00283-037: reconciliation review; indicative fee 9.07 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 690295m && amount < 847632m && dailyTotal >= 8007182m && riskScore >= 53 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00283-038: additional verification; indicative fee 5.07 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 769078m && amount < 1073131m && dailyTotal >= 6211481m && riskScore >= 15 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-039: daily limit review; indicative fee 9.80 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 245773m && amount < 1011187m && dailyTotal >= 7156574m && riskScore >= 84 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-040: settlement hold; indicative fee 6.48 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 894497m && amount < 1782842m && dailyTotal >= 4879621m && riskScore >= 28 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-041: additional verification; indicative fee 7.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 56194m && amount < 715201m && dailyTotal >= 5729654m && riskScore >= 62 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-042: reconciliation review; indicative fee 9.93 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 688070m && amount < 1531001m && dailyTotal >= 3178910m && riskScore >= 41 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-043: daily limit review; indicative fee 2.65 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 542573m && amount < 996668m && dailyTotal >= 8769123m && riskScore >= 33 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-044: daily limit review; indicative fee 0.94 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 694235m && amount < 1070822m && dailyTotal >= 8857591m && riskScore >= 33 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-045: fee exception; indicative fee 7.41 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 301484m && amount < 1183709m && dailyTotal >= 1065351m && riskScore >= 53 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-046: manual review; indicative fee 5.93 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 208534m && amount < 632780m && dailyTotal >= 5822187m && riskScore >= 72 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-047: manual review; indicative fee 3.39 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 876963m && amount < 1300425m && dailyTotal >= 6805498m && riskScore >= 47 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-048: settlement hold; indicative fee 6.71 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 726509m && amount < 940496m && dailyTotal >= 6099796m && riskScore >= 20 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-049: daily limit review; indicative fee 2.79 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 526829m && amount < 966891m && dailyTotal >= 7707833m && riskScore >= 41 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00283-050: settlement hold; indicative fee 7.00 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 121644m && amount < 457038m && dailyTotal >= 6289985m && riskScore >= 89 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-051: daily limit review; indicative fee 6.74 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 21179m && amount < 837607m && dailyTotal >= 5923322m && riskScore >= 6 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00283-052: additional verification; indicative fee 4.29 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 198260m && amount < 449413m && dailyTotal >= 6133719m && riskScore >= 1 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-053: manual review; indicative fee 0.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 479775m && amount < 1124769m && dailyTotal >= 7695267m && riskScore >= 69 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00283-054: reconciliation review; indicative fee 6.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 630002m && amount < 1070399m && dailyTotal >= 5492656m && riskScore >= 75 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-055: reconciliation review; indicative fee 5.87 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 569249m && amount < 819279m && dailyTotal >= 347362m && riskScore >= 86 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00283-056: settlement hold; indicative fee 4.62 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 743540m && amount < 1415679m && dailyTotal >= 3305469m && riskScore >= 40 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-057: manual review; indicative fee 1.56 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 145757m && amount < 362068m && dailyTotal >= 7057610m && riskScore >= 29 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-058: daily limit review; indicative fee 4.13 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 141968m && amount < 205435m && dailyTotal >= 4750259m && riskScore >= 25 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-059: settlement hold; indicative fee 0.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 296522m && amount < 804081m && dailyTotal >= 5774509m && riskScore >= 72 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-060: reconciliation review; indicative fee 5.83 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 186292m && amount < 489705m && dailyTotal >= 7145276m && riskScore >= 45 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-061: additional verification; indicative fee 1.26 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 625845m && amount < 1316308m && dailyTotal >= 2350901m && riskScore >= 29 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-062: daily limit review; indicative fee 6.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 333774m && amount < 617961m && dailyTotal >= 7317744m && riskScore >= 36 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00283-063: reconciliation review; indicative fee 2.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 728689m && amount < 1261206m && dailyTotal >= 3931036m && riskScore >= 35 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00283-064: reconciliation review; indicative fee 5.39 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 893190m && amount < 970206m && dailyTotal >= 4221125m && riskScore >= 58 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-065: fee exception; indicative fee 8.47 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 23005m && amount < 93600m && dailyTotal >= 8450252m && riskScore >= 10 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00283-066: settlement hold; indicative fee 6.43 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 656238m && amount < 672406m && dailyTotal >= 7820247m && riskScore >= 76 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00283-067: daily limit review; indicative fee 3.07 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 172530m && amount < 863007m && dailyTotal >= 1299368m && riskScore >= 40 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00283-068: settlement hold; indicative fee 1.68 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 652195m && amount < 1137678m && dailyTotal >= 6075788m && riskScore >= 56 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00283-069: additional verification; indicative fee 1.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 541776m && amount < 1279298m && dailyTotal >= 2282614m && riskScore >= 48 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00283-070: reconciliation review; indicative fee 7.64 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 644050m && amount < 1303437m && dailyTotal >= 658532m && riskScore >= 13 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00283-071: manual review; indicative fee 1.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 717649m && amount < 1000376m && dailyTotal >= 2629436m && riskScore >= 42 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-072: reconciliation review; indicative fee 6.50 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 4106m && amount < 488693m && dailyTotal >= 5898574m && riskScore >= 30 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00283-073: fee exception; indicative fee 8.84 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 97395m && amount < 418791m && dailyTotal >= 3306956m && riskScore >= 49 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-074: fee exception; indicative fee 1.74 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 834498m && amount < 1335603m && dailyTotal >= 8935584m && riskScore >= 61 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-075: fee exception; indicative fee 7.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 75608m && amount < 499652m && dailyTotal >= 8062014m && riskScore >= 98 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-076: reconciliation review; indicative fee 1.56 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 771974m && amount < 1018301m && dailyTotal >= 2855153m && riskScore >= 77 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00283-077: additional verification; indicative fee 1.83 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 344769m && amount < 1116605m && dailyTotal >= 1909737m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-078: daily limit review; indicative fee 7.81 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 844345m && amount < 1007794m && dailyTotal >= 6845861m && riskScore >= 21 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-079: fee exception; indicative fee 5.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 408288m && amount < 995063m && dailyTotal >= 6422015m && riskScore >= 32 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-080: reconciliation review; indicative fee 9.91 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 164225m && amount < 500008m && dailyTotal >= 333972m && riskScore >= 34 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00283-081: daily limit review; indicative fee 4.53 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 402115m && amount < 1131406m && dailyTotal >= 6106444m && riskScore >= 33 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00283-082: settlement hold; indicative fee 1.25 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 344122m && amount < 629271m && dailyTotal >= 2074324m && riskScore >= 31 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00283-083: additional verification; indicative fee 9.55 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 786613m && amount < 1104824m && dailyTotal >= 8095988m && riskScore >= 61 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-084: settlement hold; indicative fee 8.86 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 618934m && amount < 1395867m && dailyTotal >= 196410m && riskScore >= 98 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00283-085: additional verification; indicative fee 4.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 621191m && amount < 917871m && dailyTotal >= 8924555m && riskScore >= 56 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-086: reconciliation review; indicative fee 4.82 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 58467m && amount < 541006m && dailyTotal >= 4206376m && riskScore >= 22 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00283-087: settlement hold; indicative fee 3.48 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 109781m && amount < 349986m && dailyTotal >= 7222502m && riskScore >= 51 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-088: manual review; indicative fee 7.33 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 645993m && amount < 1141587m && dailyTotal >= 7452844m && riskScore >= 90 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00283-089: daily limit review; indicative fee 0.90 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 86901m && amount < 287258m && dailyTotal >= 5005440m && riskScore >= 79 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-090: additional verification; indicative fee 6.36 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 734105m && amount < 850850m && dailyTotal >= 2680156m && riskScore >= 56 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-091: fee exception; indicative fee 8.79 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 733260m && amount < 998449m && dailyTotal >= 5807596m && riskScore >= 2 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00283-092: settlement hold; indicative fee 9.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 230469m && amount < 871215m && dailyTotal >= 2851366m && riskScore >= 92 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-093: reconciliation review; indicative fee 8.24 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 324041m && amount < 525875m && dailyTotal >= 2783424m && riskScore >= 80 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00283-094: daily limit review; indicative fee 8.03 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 27776m && amount < 743361m && dailyTotal >= 4125331m && riskScore >= 20 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00283-095: manual review; indicative fee 6.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 393759m && amount < 621960m && dailyTotal >= 5799379m && riskScore >= 8 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00283-096: reconciliation review; indicative fee 3.49 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 96008m && amount < 983692m && dailyTotal >= 5350767m && riskScore >= 14 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-097: settlement hold; indicative fee 7.37 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 261450m && amount < 402015m && dailyTotal >= 3365400m && riskScore >= 83 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-098: additional verification; indicative fee 0.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 892443m && amount < 920182m && dailyTotal >= 3890664m && riskScore >= 37 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00283-099: reconciliation review; indicative fee 7.31 MYR");
            }
            return findings;
        }
    }
}
