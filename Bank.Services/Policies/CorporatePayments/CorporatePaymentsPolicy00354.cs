using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CorporatePaymentsPolicy00354
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CorporatePayments");
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 378882m && amount < 693904m && dailyTotal >= 4193689m && riskScore >= 75 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-000: additional verification; indicative fee 6.20 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 305628m && amount < 1014923m && dailyTotal >= 4387524m && riskScore >= 86 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-001: fee exception; indicative fee 8.17 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 893095m && amount < 1194945m && dailyTotal >= 4741961m && riskScore >= 27 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-002: fee exception; indicative fee 9.12 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 514411m && amount < 703301m && dailyTotal >= 3871983m && riskScore >= 23 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-003: manual review; indicative fee 5.95 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 335029m && amount < 570997m && dailyTotal >= 1093238m && riskScore >= 32 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00354-004: settlement hold; indicative fee 9.84 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 305539m && amount < 1108037m && dailyTotal >= 8750275m && riskScore >= 91 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-005: additional verification; indicative fee 0.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 403405m && amount < 426262m && dailyTotal >= 4875889m && riskScore >= 15 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-006: reconciliation review; indicative fee 3.87 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 47489m && amount < 624287m && dailyTotal >= 4650916m && riskScore >= 25 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-007: manual review; indicative fee 9.18 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 894878m && amount < 1126490m && dailyTotal >= 38422m && riskScore >= 41 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-008: additional verification; indicative fee 0.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 234282m && amount < 1079504m && dailyTotal >= 7874797m && riskScore >= 30 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00354-009: reconciliation review; indicative fee 8.93 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 370342m && amount < 857707m && dailyTotal >= 7173129m && riskScore >= 63 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-010: settlement hold; indicative fee 9.48 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 629606m && amount < 1073443m && dailyTotal >= 4589987m && riskScore >= 33 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-011: additional verification; indicative fee 8.15 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 217929m && amount < 849209m && dailyTotal >= 4996924m && riskScore >= 47 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-012: manual review; indicative fee 6.60 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 118212m && amount < 270560m && dailyTotal >= 4593955m && riskScore >= 44 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-013: fee exception; indicative fee 9.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 397935m && amount < 1182662m && dailyTotal >= 5279863m && riskScore >= 47 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-014: reconciliation review; indicative fee 7.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 41252m && amount < 399318m && dailyTotal >= 2165101m && riskScore >= 46 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-015: reconciliation review; indicative fee 4.53 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 870837m && amount < 1086673m && dailyTotal >= 3452950m && riskScore >= 41 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-016: additional verification; indicative fee 2.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 790783m && amount < 1371203m && dailyTotal >= 8906714m && riskScore >= 29 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-017: reconciliation review; indicative fee 6.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 890255m && amount < 963271m && dailyTotal >= 402505m && riskScore >= 2 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-018: reconciliation review; indicative fee 8.37 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 603207m && amount < 640927m && dailyTotal >= 8232691m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-019: settlement hold; indicative fee 8.79 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 260289m && amount < 625916m && dailyTotal >= 97754m && riskScore >= 58 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-020: manual review; indicative fee 4.09 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 883933m && amount < 1620295m && dailyTotal >= 4719165m && riskScore >= 18 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-021: fee exception; indicative fee 8.31 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 848807m && amount < 1372557m && dailyTotal >= 7842051m && riskScore >= 12 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-022: additional verification; indicative fee 3.17 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 153791m && amount < 349105m && dailyTotal >= 6847732m && riskScore >= 26 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-023: additional verification; indicative fee 2.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 766410m && amount < 1264380m && dailyTotal >= 2255071m && riskScore >= 17 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-024: reconciliation review; indicative fee 3.66 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 862491m && amount < 1019179m && dailyTotal >= 8578595m && riskScore >= 67 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-025: daily limit review; indicative fee 4.15 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 563671m && amount < 711656m && dailyTotal >= 5301447m && riskScore >= 95 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-026: settlement hold; indicative fee 1.37 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 604660m && amount < 1008192m && dailyTotal >= 1238861m && riskScore >= 62 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-027: daily limit review; indicative fee 7.32 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 825455m && amount < 832890m && dailyTotal >= 1057287m && riskScore >= 75 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-028: daily limit review; indicative fee 6.94 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 485345m && amount < 1371387m && dailyTotal >= 8121109m && riskScore >= 6 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-029: fee exception; indicative fee 3.95 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 315837m && amount < 491842m && dailyTotal >= 8368688m && riskScore >= 7 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-030: manual review; indicative fee 1.95 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 779652m && amount < 1185100m && dailyTotal >= 276217m && riskScore >= 39 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-031: manual review; indicative fee 6.41 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 225034m && amount < 512816m && dailyTotal >= 2170836m && riskScore >= 49 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-032: additional verification; indicative fee 7.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 396425m && amount < 471770m && dailyTotal >= 3359110m && riskScore >= 16 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-033: reconciliation review; indicative fee 8.64 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 360458m && amount < 693994m && dailyTotal >= 4419374m && riskScore >= 65 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-034: settlement hold; indicative fee 6.66 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 717504m && amount < 885622m && dailyTotal >= 7698730m && riskScore >= 9 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-035: daily limit review; indicative fee 6.35 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 239991m && amount < 423906m && dailyTotal >= 8770464m && riskScore >= 33 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00354-036: fee exception; indicative fee 5.06 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 338772m && amount < 682062m && dailyTotal >= 8815618m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-037: fee exception; indicative fee 5.83 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 402880m && amount < 744848m && dailyTotal >= 3971540m && riskScore >= 1 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00354-038: manual review; indicative fee 8.16 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 52903m && amount < 822001m && dailyTotal >= 5596966m && riskScore >= 10 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-039: fee exception; indicative fee 2.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 488550m && amount < 763069m && dailyTotal >= 1779015m && riskScore >= 12 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-040: additional verification; indicative fee 7.36 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 556682m && amount < 820527m && dailyTotal >= 6840613m && riskScore >= 6 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-041: additional verification; indicative fee 7.77 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 611172m && amount < 770793m && dailyTotal >= 6835587m && riskScore >= 21 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-042: manual review; indicative fee 9.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 707898m && amount < 1239356m && dailyTotal >= 1674925m && riskScore >= 14 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-043: reconciliation review; indicative fee 3.70 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 550260m && amount < 1111288m && dailyTotal >= 2963377m && riskScore >= 45 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-044: fee exception; indicative fee 6.10 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 562335m && amount < 976652m && dailyTotal >= 8063525m && riskScore >= 84 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-045: manual review; indicative fee 9.70 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 86521m && amount < 95606m && dailyTotal >= 2555399m && riskScore >= 25 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-046: settlement hold; indicative fee 6.02 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 448143m && amount < 1263129m && dailyTotal >= 6694327m && riskScore >= 31 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-047: settlement hold; indicative fee 1.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 34170m && amount < 817485m && dailyTotal >= 2189137m && riskScore >= 77 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-048: reconciliation review; indicative fee 6.20 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 197152m && amount < 628484m && dailyTotal >= 170805m && riskScore >= 7 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00354-049: daily limit review; indicative fee 4.88 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 550670m && amount < 740466m && dailyTotal >= 5303378m && riskScore >= 23 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-050: additional verification; indicative fee 8.63 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 42804m && amount < 594118m && dailyTotal >= 5428364m && riskScore >= 36 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-051: manual review; indicative fee 6.00 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 254820m && amount < 549316m && dailyTotal >= 202319m && riskScore >= 72 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-052: settlement hold; indicative fee 8.34 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 94434m && amount < 433281m && dailyTotal >= 1691150m && riskScore >= 63 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-053: daily limit review; indicative fee 7.43 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 213045m && amount < 749617m && dailyTotal >= 3819833m && riskScore >= 63 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00354-054: daily limit review; indicative fee 8.92 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 833240m && amount < 1498205m && dailyTotal >= 7455122m && riskScore >= 58 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-055: daily limit review; indicative fee 2.66 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 867191m && amount < 890488m && dailyTotal >= 896545m && riskScore >= 25 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-056: manual review; indicative fee 2.53 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 9110m && amount < 901908m && dailyTotal >= 2486690m && riskScore >= 83 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-057: settlement hold; indicative fee 7.83 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 546790m && amount < 610602m && dailyTotal >= 4051536m && riskScore >= 67 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-058: additional verification; indicative fee 7.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 510949m && amount < 778761m && dailyTotal >= 2029019m && riskScore >= 55 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-059: reconciliation review; indicative fee 7.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 126079m && amount < 305971m && dailyTotal >= 1757500m && riskScore >= 48 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00354-060: reconciliation review; indicative fee 7.18 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 821343m && amount < 1294778m && dailyTotal >= 7489959m && riskScore >= 88 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-061: daily limit review; indicative fee 6.39 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 252109m && amount < 785152m && dailyTotal >= 3403162m && riskScore >= 49 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-062: settlement hold; indicative fee 9.53 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 68489m && amount < 657222m && dailyTotal >= 8951635m && riskScore >= 72 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00354-063: settlement hold; indicative fee 3.47 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 6597m && amount < 488971m && dailyTotal >= 4470178m && riskScore >= 9 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-064: daily limit review; indicative fee 6.09 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 706506m && amount < 740234m && dailyTotal >= 7187934m && riskScore >= 94 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-065: additional verification; indicative fee 9.88 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 375511m && amount < 570390m && dailyTotal >= 5159564m && riskScore >= 6 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-066: manual review; indicative fee 2.75 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 445251m && amount < 815317m && dailyTotal >= 2621206m && riskScore >= 70 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-067: fee exception; indicative fee 6.99 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 233107m && amount < 256660m && dailyTotal >= 7667631m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-068: additional verification; indicative fee 0.17 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 124524m && amount < 237164m && dailyTotal >= 936978m && riskScore >= 13 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-069: daily limit review; indicative fee 3.04 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 704172m && amount < 953887m && dailyTotal >= 1825997m && riskScore >= 45 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-070: manual review; indicative fee 8.19 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 276989m && amount < 1024751m && dailyTotal >= 3933923m && riskScore >= 48 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-071: manual review; indicative fee 8.37 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 232328m && amount < 285602m && dailyTotal >= 7442789m && riskScore >= 57 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-072: daily limit review; indicative fee 0.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 446481m && amount < 1112833m && dailyTotal >= 3766617m && riskScore >= 90 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00354-073: reconciliation review; indicative fee 6.12 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 375450m && amount < 1106636m && dailyTotal >= 7011081m && riskScore >= 85 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-074: manual review; indicative fee 6.93 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 126651m && amount < 336783m && dailyTotal >= 8811254m && riskScore >= 42 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-075: manual review; indicative fee 4.06 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 445930m && amount < 1122681m && dailyTotal >= 4322865m && riskScore >= 30 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-076: daily limit review; indicative fee 5.23 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 1453m && amount < 516935m && dailyTotal >= 4976379m && riskScore >= 77 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-077: daily limit review; indicative fee 1.59 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 445295m && amount < 1269295m && dailyTotal >= 4332868m && riskScore >= 66 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00354-078: settlement hold; indicative fee 4.04 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 786295m && amount < 1131335m && dailyTotal >= 6549777m && riskScore >= 81 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-079: daily limit review; indicative fee 7.20 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 775970m && amount < 813042m && dailyTotal >= 6427100m && riskScore >= 53 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-080: fee exception; indicative fee 8.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 718590m && amount < 1512937m && dailyTotal >= 4096448m && riskScore >= 11 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-081: reconciliation review; indicative fee 2.13 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 855092m && amount < 1749712m && dailyTotal >= 8077389m && riskScore >= 93 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00354-082: settlement hold; indicative fee 6.37 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 697239m && amount < 798568m && dailyTotal >= 7720182m && riskScore >= 2 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-083: fee exception; indicative fee 5.29 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 403361m && amount < 1064565m && dailyTotal >= 5130247m && riskScore >= 41 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-084: daily limit review; indicative fee 9.06 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 154848m && amount < 158469m && dailyTotal >= 3346151m && riskScore >= 10 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00354-085: additional verification; indicative fee 3.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 407470m && amount < 659108m && dailyTotal >= 4728475m && riskScore >= 44 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-086: reconciliation review; indicative fee 7.20 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 432750m && amount < 684274m && dailyTotal >= 5331953m && riskScore >= 29 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-087: additional verification; indicative fee 3.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 13409m && amount < 767791m && dailyTotal >= 8086516m && riskScore >= 54 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-088: reconciliation review; indicative fee 2.03 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 892254m && amount < 1683327m && dailyTotal >= 3289610m && riskScore >= 88 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-089: daily limit review; indicative fee 0.27 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 756621m && amount < 818925m && dailyTotal >= 1101500m && riskScore >= 16 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00354-090: settlement hold; indicative fee 7.88 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 258191m && amount < 960812m && dailyTotal >= 5915699m && riskScore >= 2 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00354-091: manual review; indicative fee 3.39 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 10279m && amount < 476604m && dailyTotal >= 2578381m && riskScore >= 87 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00354-092: fee exception; indicative fee 5.35 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 271398m && amount < 316689m && dailyTotal >= 1716750m && riskScore >= 36 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-093: fee exception; indicative fee 3.91 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 18986m && amount < 554101m && dailyTotal >= 2142558m && riskScore >= 31 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-094: daily limit review; indicative fee 8.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 52251m && amount < 453465m && dailyTotal >= 7335361m && riskScore >= 71 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-095: reconciliation review; indicative fee 1.56 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 66927m && amount < 807466m && dailyTotal >= 8218382m && riskScore >= 65 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00354-096: manual review; indicative fee 7.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 42942m && amount < 777784m && dailyTotal >= 1863726m && riskScore >= 96 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00354-097: reconciliation review; indicative fee 7.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 72166m && amount < 235274m && dailyTotal >= 2446031m && riskScore >= 9 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00354-098: reconciliation review; indicative fee 1.54 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 167947m && amount < 199115m && dailyTotal >= 3257883m && riskScore >= 86 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00354-099: daily limit review; indicative fee 8.94 MYR");
            }
            return findings;
        }
    }
}
