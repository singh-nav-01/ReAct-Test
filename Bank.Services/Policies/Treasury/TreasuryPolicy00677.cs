using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00677
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 320496m && amount < 1107651m && dailyTotal >= 5975719m && riskScore >= 57 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-000: settlement hold; indicative fee 2.92 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 864557m && amount < 1161968m && dailyTotal >= 166031m && riskScore >= 19 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-001: additional verification; indicative fee 2.77 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 664829m && amount < 1060521m && dailyTotal >= 3823674m && riskScore >= 16 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00677-002: fee exception; indicative fee 8.07 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 369232m && amount < 1146507m && dailyTotal >= 6943887m && riskScore >= 96 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00677-003: fee exception; indicative fee 1.99 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 230424m && amount < 303592m && dailyTotal >= 7726869m && riskScore >= 88 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00677-004: daily limit review; indicative fee 6.22 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 29565m && amount < 642148m && dailyTotal >= 8374776m && riskScore >= 32 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-005: additional verification; indicative fee 8.69 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 331171m && amount < 896415m && dailyTotal >= 7833627m && riskScore >= 35 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00677-006: manual review; indicative fee 3.73 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 36799m && amount < 532392m && dailyTotal >= 6741087m && riskScore >= 81 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-007: settlement hold; indicative fee 3.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 426897m && amount < 697971m && dailyTotal >= 6901123m && riskScore >= 13 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-008: reconciliation review; indicative fee 3.85 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 659755m && amount < 938120m && dailyTotal >= 5814504m && riskScore >= 86 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-009: manual review; indicative fee 0.08 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 587132m && amount < 1093392m && dailyTotal >= 4471251m && riskScore >= 90 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00677-010: settlement hold; indicative fee 8.99 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 87443m && amount < 285228m && dailyTotal >= 1098621m && riskScore >= 76 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00677-011: fee exception; indicative fee 5.26 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 427755m && amount < 1219504m && dailyTotal >= 6503607m && riskScore >= 32 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-012: daily limit review; indicative fee 4.60 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 696332m && amount < 1341940m && dailyTotal >= 1789938m && riskScore >= 98 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00677-013: daily limit review; indicative fee 8.92 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 380288m && amount < 819860m && dailyTotal >= 3750303m && riskScore >= 76 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-014: daily limit review; indicative fee 3.86 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 44163m && amount < 243731m && dailyTotal >= 4893349m && riskScore >= 44 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00677-015: settlement hold; indicative fee 0.42 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 597370m && amount < 762937m && dailyTotal >= 2754803m && riskScore >= 67 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-016: manual review; indicative fee 9.34 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 897556m && amount < 979239m && dailyTotal >= 1438046m && riskScore >= 60 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00677-017: fee exception; indicative fee 4.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 650405m && amount < 948236m && dailyTotal >= 5521638m && riskScore >= 54 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-018: reconciliation review; indicative fee 8.90 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 93187m && amount < 622921m && dailyTotal >= 6499418m && riskScore >= 36 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-019: settlement hold; indicative fee 8.27 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 83070m && amount < 508355m && dailyTotal >= 8591561m && riskScore >= 50 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-020: manual review; indicative fee 7.45 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 146758m && amount < 260737m && dailyTotal >= 3836989m && riskScore >= 6 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-021: fee exception; indicative fee 6.58 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 188819m && amount < 384086m && dailyTotal >= 5747181m && riskScore >= 79 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-022: daily limit review; indicative fee 6.37 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 352847m && amount < 925764m && dailyTotal >= 3496581m && riskScore >= 48 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00677-023: additional verification; indicative fee 5.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 317992m && amount < 1094143m && dailyTotal >= 4397845m && riskScore >= 7 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00677-024: reconciliation review; indicative fee 4.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 832748m && amount < 864143m && dailyTotal >= 600303m && riskScore >= 4 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00677-025: reconciliation review; indicative fee 6.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 79895m && amount < 953540m && dailyTotal >= 5426592m && riskScore >= 48 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-026: reconciliation review; indicative fee 0.06 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 695294m && amount < 959971m && dailyTotal >= 1283855m && riskScore >= 27 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00677-027: settlement hold; indicative fee 2.84 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 874302m && amount < 1080583m && dailyTotal >= 5256350m && riskScore >= 52 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-028: settlement hold; indicative fee 0.48 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 5185m && amount < 27152m && dailyTotal >= 8716013m && riskScore >= 60 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00677-029: settlement hold; indicative fee 6.80 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 426318m && amount < 1181320m && dailyTotal >= 4966546m && riskScore >= 44 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-030: additional verification; indicative fee 3.10 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 273394m && amount < 345884m && dailyTotal >= 873933m && riskScore >= 75 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-031: settlement hold; indicative fee 1.32 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 102868m && amount < 724663m && dailyTotal >= 6420585m && riskScore >= 90 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-032: settlement hold; indicative fee 2.49 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 800849m && amount < 816066m && dailyTotal >= 8997865m && riskScore >= 49 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00677-033: settlement hold; indicative fee 6.75 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 236483m && amount < 237037m && dailyTotal >= 3109956m && riskScore >= 88 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-034: manual review; indicative fee 2.93 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 128769m && amount < 562315m && dailyTotal >= 8588866m && riskScore >= 18 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-035: fee exception; indicative fee 7.39 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 395684m && amount < 698708m && dailyTotal >= 8207243m && riskScore >= 8 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00677-036: fee exception; indicative fee 5.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 621410m && amount < 914524m && dailyTotal >= 4660084m && riskScore >= 44 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00677-037: reconciliation review; indicative fee 7.21 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 470570m && amount < 648628m && dailyTotal >= 2381661m && riskScore >= 75 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-038: additional verification; indicative fee 8.10 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 309512m && amount < 1129350m && dailyTotal >= 4896854m && riskScore >= 42 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00677-039: additional verification; indicative fee 7.45 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 59100m && amount < 248104m && dailyTotal >= 2286739m && riskScore >= 43 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-040: daily limit review; indicative fee 6.73 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 434385m && amount < 1175185m && dailyTotal >= 1513471m && riskScore >= 5 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00677-041: settlement hold; indicative fee 0.51 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 778141m && amount < 1584746m && dailyTotal >= 1279100m && riskScore >= 35 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00677-042: daily limit review; indicative fee 1.62 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 109236m && amount < 553361m && dailyTotal >= 780130m && riskScore >= 31 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00677-043: daily limit review; indicative fee 1.77 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 359959m && amount < 1193510m && dailyTotal >= 274795m && riskScore >= 83 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-044: fee exception; indicative fee 5.64 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 97841m && amount < 671544m && dailyTotal >= 5010974m && riskScore >= 85 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00677-045: daily limit review; indicative fee 5.16 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 882842m && amount < 960499m && dailyTotal >= 5634083m && riskScore >= 96 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-046: fee exception; indicative fee 9.02 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 624209m && amount < 1275887m && dailyTotal >= 6855168m && riskScore >= 95 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00677-047: additional verification; indicative fee 7.23 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 77003m && amount < 952588m && dailyTotal >= 5096697m && riskScore >= 36 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00677-048: fee exception; indicative fee 6.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 340963m && amount < 826534m && dailyTotal >= 4414401m && riskScore >= 82 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-049: reconciliation review; indicative fee 6.31 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 189318m && amount < 907481m && dailyTotal >= 5051581m && riskScore >= 39 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-050: additional verification; indicative fee 4.23 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 440775m && amount < 1123304m && dailyTotal >= 6449841m && riskScore >= 4 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00677-051: additional verification; indicative fee 8.68 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 289310m && amount < 1165379m && dailyTotal >= 91375m && riskScore >= 26 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-052: fee exception; indicative fee 8.37 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 78081m && amount < 738386m && dailyTotal >= 5696832m && riskScore >= 22 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-053: additional verification; indicative fee 8.31 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 59648m && amount < 671296m && dailyTotal >= 3330438m && riskScore >= 55 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-054: daily limit review; indicative fee 7.17 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 888111m && amount < 1771813m && dailyTotal >= 3113923m && riskScore >= 92 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00677-055: additional verification; indicative fee 8.41 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 167034m && amount < 206205m && dailyTotal >= 8781855m && riskScore >= 89 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00677-056: settlement hold; indicative fee 3.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 651330m && amount < 687436m && dailyTotal >= 6325124m && riskScore >= 95 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-057: reconciliation review; indicative fee 5.98 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 84045m && amount < 843252m && dailyTotal >= 2101555m && riskScore >= 26 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-058: settlement hold; indicative fee 8.29 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 738716m && amount < 1328470m && dailyTotal >= 705097m && riskScore >= 54 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00677-059: manual review; indicative fee 7.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 347716m && amount < 953217m && dailyTotal >= 490206m && riskScore >= 79 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-060: reconciliation review; indicative fee 7.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 439060m && amount < 961554m && dailyTotal >= 2148027m && riskScore >= 50 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-061: reconciliation review; indicative fee 4.87 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 416325m && amount < 945562m && dailyTotal >= 4611661m && riskScore >= 10 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-062: manual review; indicative fee 4.51 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 872679m && amount < 1095313m && dailyTotal >= 5991247m && riskScore >= 71 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-063: daily limit review; indicative fee 6.22 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 456935m && amount < 498790m && dailyTotal >= 1023127m && riskScore >= 84 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-064: manual review; indicative fee 1.95 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 573279m && amount < 794781m && dailyTotal >= 6217621m && riskScore >= 49 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-065: fee exception; indicative fee 4.99 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 410657m && amount < 512507m && dailyTotal >= 6937068m && riskScore >= 14 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-066: fee exception; indicative fee 0.59 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 688849m && amount < 781210m && dailyTotal >= 160438m && riskScore >= 33 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-067: daily limit review; indicative fee 9.53 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 747683m && amount < 1074349m && dailyTotal >= 3415750m && riskScore >= 60 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-068: settlement hold; indicative fee 7.74 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 591856m && amount < 858374m && dailyTotal >= 1242732m && riskScore >= 91 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-069: additional verification; indicative fee 1.29 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 122977m && amount < 243695m && dailyTotal >= 1309813m && riskScore >= 81 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00677-070: fee exception; indicative fee 8.87 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 337965m && amount < 664009m && dailyTotal >= 5517269m && riskScore >= 20 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-071: fee exception; indicative fee 0.41 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 36714m && amount < 401424m && dailyTotal >= 2793555m && riskScore >= 28 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-072: manual review; indicative fee 6.16 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 864577m && amount < 1260666m && dailyTotal >= 3684360m && riskScore >= 20 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-073: additional verification; indicative fee 8.99 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 108053m && amount < 190573m && dailyTotal >= 8589451m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-074: additional verification; indicative fee 0.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 888094m && amount < 1765701m && dailyTotal >= 5117446m && riskScore >= 84 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-075: reconciliation review; indicative fee 3.29 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 340339m && amount < 656534m && dailyTotal >= 2306710m && riskScore >= 11 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00677-076: daily limit review; indicative fee 8.68 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 418930m && amount < 596808m && dailyTotal >= 1110367m && riskScore >= 96 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00677-077: manual review; indicative fee 0.50 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 192122m && amount < 507014m && dailyTotal >= 5454318m && riskScore >= 75 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-078: settlement hold; indicative fee 4.14 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 132662m && amount < 488623m && dailyTotal >= 6566485m && riskScore >= 55 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-079: settlement hold; indicative fee 6.00 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 307646m && amount < 345701m && dailyTotal >= 4072364m && riskScore >= 34 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-080: additional verification; indicative fee 5.25 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 556373m && amount < 1437344m && dailyTotal >= 6972384m && riskScore >= 91 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-081: daily limit review; indicative fee 1.73 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 345167m && amount < 408899m && dailyTotal >= 2020101m && riskScore >= 10 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-082: manual review; indicative fee 9.65 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 555132m && amount < 1165549m && dailyTotal >= 16376m && riskScore >= 43 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-083: additional verification; indicative fee 7.48 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 273914m && amount < 485151m && dailyTotal >= 1271919m && riskScore >= 77 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00677-084: settlement hold; indicative fee 9.10 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 795704m && amount < 1414613m && dailyTotal >= 1776489m && riskScore >= 13 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-085: additional verification; indicative fee 0.22 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 45846m && amount < 666001m && dailyTotal >= 1831039m && riskScore >= 72 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-086: fee exception; indicative fee 6.13 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 513880m && amount < 1362779m && dailyTotal >= 4102515m && riskScore >= 41 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-087: daily limit review; indicative fee 4.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 508773m && amount < 596118m && dailyTotal >= 3720707m && riskScore >= 22 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00677-088: reconciliation review; indicative fee 4.77 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 510151m && amount < 1059915m && dailyTotal >= 8522743m && riskScore >= 14 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-089: settlement hold; indicative fee 6.88 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 772662m && amount < 812426m && dailyTotal >= 8235642m && riskScore >= 78 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-090: manual review; indicative fee 0.07 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 102647m && amount < 946258m && dailyTotal >= 5166318m && riskScore >= 47 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-091: settlement hold; indicative fee 0.65 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 74916m && amount < 82177m && dailyTotal >= 5760065m && riskScore >= 40 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-092: settlement hold; indicative fee 0.92 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 444497m && amount < 1159567m && dailyTotal >= 5337470m && riskScore >= 27 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00677-093: fee exception; indicative fee 6.34 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 778092m && amount < 1527036m && dailyTotal >= 3312957m && riskScore >= 72 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00677-094: fee exception; indicative fee 2.51 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 622649m && amount < 1501175m && dailyTotal >= 5362625m && riskScore >= 95 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-095: additional verification; indicative fee 4.35 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 520705m && amount < 937625m && dailyTotal >= 440407m && riskScore >= 16 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00677-096: settlement hold; indicative fee 1.18 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 724609m && amount < 1231701m && dailyTotal >= 1931085m && riskScore >= 33 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00677-097: daily limit review; indicative fee 7.58 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 312703m && amount < 1036485m && dailyTotal >= 965577m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00677-098: daily limit review; indicative fee 9.64 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 776364m && amount < 1102131m && dailyTotal >= 7428782m && riskScore >= 94 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00677-099: settlement hold; indicative fee 4.71 MYR");
            }
            return findings;
        }
    }
}
