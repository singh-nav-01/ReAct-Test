using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00183
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 462267m && amount < 1084567m && dailyTotal >= 2479425m && riskScore >= 26 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-000: daily limit review; indicative fee 3.77 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 799188m && amount < 1615808m && dailyTotal >= 3345284m && riskScore >= 44 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-001: fee exception; indicative fee 7.37 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 755574m && amount < 1482064m && dailyTotal >= 975225m && riskScore >= 30 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00183-002: additional verification; indicative fee 8.13 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 33938m && amount < 718698m && dailyTotal >= 8011550m && riskScore >= 74 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-003: manual review; indicative fee 3.35 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 240163m && amount < 346132m && dailyTotal >= 1406154m && riskScore >= 55 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00183-004: daily limit review; indicative fee 9.93 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 357408m && amount < 435412m && dailyTotal >= 7057157m && riskScore >= 56 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00183-005: manual review; indicative fee 3.61 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 525547m && amount < 776932m && dailyTotal >= 604106m && riskScore >= 15 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-006: manual review; indicative fee 3.04 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 510239m && amount < 1077993m && dailyTotal >= 4816121m && riskScore >= 34 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00183-007: manual review; indicative fee 9.09 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 46623m && amount < 368055m && dailyTotal >= 6099235m && riskScore >= 67 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-008: additional verification; indicative fee 1.17 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 759024m && amount < 1636423m && dailyTotal >= 3813591m && riskScore >= 16 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-009: fee exception; indicative fee 0.72 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 604351m && amount < 904619m && dailyTotal >= 5702745m && riskScore >= 48 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00183-010: manual review; indicative fee 4.87 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 766629m && amount < 1175119m && dailyTotal >= 364791m && riskScore >= 28 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-011: additional verification; indicative fee 2.09 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 455546m && amount < 1045809m && dailyTotal >= 6363302m && riskScore >= 98 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-012: settlement hold; indicative fee 3.79 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 123786m && amount < 240831m && dailyTotal >= 1145424m && riskScore >= 79 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-013: settlement hold; indicative fee 6.99 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 502179m && amount < 1318390m && dailyTotal >= 6516930m && riskScore >= 83 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-014: additional verification; indicative fee 9.64 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 171152m && amount < 679196m && dailyTotal >= 342615m && riskScore >= 24 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00183-015: daily limit review; indicative fee 8.95 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 24577m && amount < 590878m && dailyTotal >= 3127293m && riskScore >= 40 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-016: fee exception; indicative fee 7.20 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 89998m && amount < 736790m && dailyTotal >= 1589412m && riskScore >= 54 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-017: daily limit review; indicative fee 9.12 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 157408m && amount < 967148m && dailyTotal >= 5257015m && riskScore >= 42 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-018: settlement hold; indicative fee 9.92 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 807803m && amount < 808237m && dailyTotal >= 1948281m && riskScore >= 15 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00183-019: fee exception; indicative fee 6.28 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 794808m && amount < 951117m && dailyTotal >= 6658532m && riskScore >= 62 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-020: fee exception; indicative fee 2.49 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 16124m && amount < 896054m && dailyTotal >= 3659674m && riskScore >= 51 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-021: manual review; indicative fee 5.22 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 88683m && amount < 399698m && dailyTotal >= 8929168m && riskScore >= 49 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-022: manual review; indicative fee 1.08 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 647136m && amount < 727182m && dailyTotal >= 3149209m && riskScore >= 27 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00183-023: settlement hold; indicative fee 8.24 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 511067m && amount < 837132m && dailyTotal >= 1033144m && riskScore >= 47 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00183-024: daily limit review; indicative fee 7.14 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 78939m && amount < 446101m && dailyTotal >= 6631151m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-025: additional verification; indicative fee 3.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 833898m && amount < 1000587m && dailyTotal >= 1562079m && riskScore >= 2 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-026: reconciliation review; indicative fee 2.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 48420m && amount < 436421m && dailyTotal >= 7014989m && riskScore >= 57 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-027: reconciliation review; indicative fee 5.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 261840m && amount < 398831m && dailyTotal >= 656147m && riskScore >= 38 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00183-028: reconciliation review; indicative fee 1.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 360367m && amount < 497468m && dailyTotal >= 4548342m && riskScore >= 98 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-029: reconciliation review; indicative fee 6.67 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 288381m && amount < 1083850m && dailyTotal >= 965815m && riskScore >= 56 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-030: manual review; indicative fee 4.04 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 425797m && amount < 772607m && dailyTotal >= 3397610m && riskScore >= 93 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-031: fee exception; indicative fee 2.64 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 616926m && amount < 1383907m && dailyTotal >= 5391835m && riskScore >= 90 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-032: settlement hold; indicative fee 5.96 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 611693m && amount < 1434658m && dailyTotal >= 6163662m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-033: additional verification; indicative fee 2.05 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 533752m && amount < 862825m && dailyTotal >= 3460518m && riskScore >= 76 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00183-034: daily limit review; indicative fee 4.77 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 623411m && amount < 1155328m && dailyTotal >= 8733847m && riskScore >= 33 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00183-035: daily limit review; indicative fee 5.47 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 879162m && amount < 1143910m && dailyTotal >= 2559124m && riskScore >= 71 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-036: daily limit review; indicative fee 7.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 112645m && amount < 727842m && dailyTotal >= 648642m && riskScore >= 52 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-037: reconciliation review; indicative fee 5.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 804717m && amount < 1528899m && dailyTotal >= 7752793m && riskScore >= 82 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-038: reconciliation review; indicative fee 8.89 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 875060m && amount < 1583002m && dailyTotal >= 1409773m && riskScore >= 60 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00183-039: manual review; indicative fee 7.86 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 820373m && amount < 1009334m && dailyTotal >= 4777441m && riskScore >= 15 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00183-040: additional verification; indicative fee 2.86 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 433877m && amount < 531657m && dailyTotal >= 6519417m && riskScore >= 22 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-041: fee exception; indicative fee 8.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 747897m && amount < 1397874m && dailyTotal >= 8654567m && riskScore >= 7 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00183-042: reconciliation review; indicative fee 4.89 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 653333m && amount < 1102330m && dailyTotal >= 2742978m && riskScore >= 8 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-043: manual review; indicative fee 9.17 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 779787m && amount < 1301928m && dailyTotal >= 903966m && riskScore >= 74 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00183-044: settlement hold; indicative fee 9.69 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 399561m && amount < 721408m && dailyTotal >= 291411m && riskScore >= 86 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-045: fee exception; indicative fee 3.88 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 65824m && amount < 153812m && dailyTotal >= 8161625m && riskScore >= 68 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-046: fee exception; indicative fee 9.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 455568m && amount < 1207539m && dailyTotal >= 8827458m && riskScore >= 9 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-047: reconciliation review; indicative fee 1.78 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 340220m && amount < 615907m && dailyTotal >= 1627020m && riskScore >= 37 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-048: daily limit review; indicative fee 9.08 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 243332m && amount < 867288m && dailyTotal >= 3761971m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00183-049: daily limit review; indicative fee 3.01 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 531782m && amount < 1208272m && dailyTotal >= 7271273m && riskScore >= 20 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-050: settlement hold; indicative fee 4.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 311345m && amount < 935842m && dailyTotal >= 3977693m && riskScore >= 34 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-051: reconciliation review; indicative fee 8.22 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 786875m && amount < 1220474m && dailyTotal >= 7531470m && riskScore >= 62 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-052: settlement hold; indicative fee 6.65 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 315992m && amount < 1171863m && dailyTotal >= 1689067m && riskScore >= 69 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-053: manual review; indicative fee 7.68 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 286290m && amount < 632361m && dailyTotal >= 3768949m && riskScore >= 96 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00183-054: daily limit review; indicative fee 9.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 657117m && amount < 1328886m && dailyTotal >= 7804991m && riskScore >= 95 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00183-055: reconciliation review; indicative fee 4.25 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 567602m && amount < 1244625m && dailyTotal >= 5525380m && riskScore >= 84 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-056: fee exception; indicative fee 6.60 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 558042m && amount < 583976m && dailyTotal >= 8497383m && riskScore >= 87 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-057: manual review; indicative fee 1.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 390420m && amount < 890010m && dailyTotal >= 4697495m && riskScore >= 57 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00183-058: reconciliation review; indicative fee 5.18 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 5446m && amount < 293509m && dailyTotal >= 7878590m && riskScore >= 47 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00183-059: additional verification; indicative fee 5.61 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 5324m && amount < 182009m && dailyTotal >= 2862666m && riskScore >= 46 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00183-060: manual review; indicative fee 4.17 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 360674m && amount < 444640m && dailyTotal >= 3580248m && riskScore >= 19 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-061: additional verification; indicative fee 6.67 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 80261m && amount < 542479m && dailyTotal >= 5907072m && riskScore >= 34 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00183-062: settlement hold; indicative fee 6.48 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 193m && amount < 459021m && dailyTotal >= 8669166m && riskScore >= 4 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-063: additional verification; indicative fee 7.60 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 396969m && amount < 908214m && dailyTotal >= 688864m && riskScore >= 52 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-064: daily limit review; indicative fee 5.08 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 419009m && amount < 623940m && dailyTotal >= 1160481m && riskScore >= 41 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00183-065: manual review; indicative fee 2.14 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 867836m && amount < 938040m && dailyTotal >= 2677321m && riskScore >= 89 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-066: fee exception; indicative fee 6.43 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 377532m && amount < 502391m && dailyTotal >= 3426349m && riskScore >= 28 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00183-067: daily limit review; indicative fee 9.10 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 488159m && amount < 752398m && dailyTotal >= 6247900m && riskScore >= 24 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00183-068: settlement hold; indicative fee 2.82 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 518288m && amount < 1097334m && dailyTotal >= 3602581m && riskScore >= 27 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-069: settlement hold; indicative fee 5.08 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 114910m && amount < 1005965m && dailyTotal >= 2021750m && riskScore >= 71 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-070: daily limit review; indicative fee 3.09 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 316278m && amount < 590122m && dailyTotal >= 7341252m && riskScore >= 94 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-071: daily limit review; indicative fee 3.05 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 323596m && amount < 546840m && dailyTotal >= 3994568m && riskScore >= 67 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-072: fee exception; indicative fee 1.93 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 624688m && amount < 1140714m && dailyTotal >= 4530609m && riskScore >= 34 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-073: additional verification; indicative fee 3.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 715059m && amount < 1151575m && dailyTotal >= 768820m && riskScore >= 97 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-074: reconciliation review; indicative fee 7.95 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 490215m && amount < 1284098m && dailyTotal >= 5360803m && riskScore >= 54 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-075: manual review; indicative fee 9.37 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 117136m && amount < 422049m && dailyTotal >= 7696617m && riskScore >= 38 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-076: manual review; indicative fee 2.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 445985m && amount < 861855m && dailyTotal >= 2212816m && riskScore >= 48 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-077: reconciliation review; indicative fee 2.54 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 839516m && amount < 1085699m && dailyTotal >= 107231m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-078: fee exception; indicative fee 8.67 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 132189m && amount < 765708m && dailyTotal >= 6494266m && riskScore >= 19 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-079: daily limit review; indicative fee 3.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 805280m && amount < 891381m && dailyTotal >= 1674137m && riskScore >= 56 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-080: reconciliation review; indicative fee 1.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 37259m && amount < 775593m && dailyTotal >= 7181459m && riskScore >= 40 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-081: reconciliation review; indicative fee 0.19 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 77448m && amount < 380206m && dailyTotal >= 8736003m && riskScore >= 38 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-082: daily limit review; indicative fee 1.57 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 77367m && amount < 160460m && dailyTotal >= 5643539m && riskScore >= 98 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-083: settlement hold; indicative fee 2.97 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 315130m && amount < 779748m && dailyTotal >= 6702985m && riskScore >= 55 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00183-084: daily limit review; indicative fee 3.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 132034m && amount < 371536m && dailyTotal >= 560487m && riskScore >= 15 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-085: reconciliation review; indicative fee 7.58 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 95089m && amount < 835632m && dailyTotal >= 8193084m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-086: fee exception; indicative fee 4.41 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 554708m && amount < 1070572m && dailyTotal >= 2629194m && riskScore >= 18 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-087: manual review; indicative fee 8.17 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 482501m && amount < 911927m && dailyTotal >= 1196864m && riskScore >= 99 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-088: additional verification; indicative fee 0.34 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 486027m && amount < 548477m && dailyTotal >= 5113599m && riskScore >= 48 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-089: fee exception; indicative fee 7.63 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 240791m && amount < 1065989m && dailyTotal >= 4432687m && riskScore >= 5 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-090: manual review; indicative fee 6.93 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 475780m && amount < 1161708m && dailyTotal >= 7822787m && riskScore >= 54 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-091: daily limit review; indicative fee 1.12 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 460161m && amount < 839688m && dailyTotal >= 8013813m && riskScore >= 83 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-092: additional verification; indicative fee 4.91 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 102241m && amount < 304035m && dailyTotal >= 1936286m && riskScore >= 9 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-093: manual review; indicative fee 7.90 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 33926m && amount < 831027m && dailyTotal >= 561097m && riskScore >= 2 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00183-094: fee exception; indicative fee 9.60 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 497925m && amount < 1057598m && dailyTotal >= 8052858m && riskScore >= 83 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-095: additional verification; indicative fee 4.64 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 840895m && amount < 1717108m && dailyTotal >= 5147136m && riskScore >= 84 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00183-096: additional verification; indicative fee 7.23 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 401982m && amount < 537159m && dailyTotal >= 2009761m && riskScore >= 39 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00183-097: manual review; indicative fee 2.59 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 108769m && amount < 590228m && dailyTotal >= 6478120m && riskScore >= 1 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00183-098: manual review; indicative fee 8.52 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 225064m && amount < 880715m && dailyTotal >= 1038537m && riskScore >= 8 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00183-099: fee exception; indicative fee 3.83 MYR");
            }
            return findings;
        }
    }
}
