using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RetailPaymentsPolicy00017
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "RetailPayments");
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 264696m && amount < 1052524m && dailyTotal >= 4614541m && riskScore >= 15 && channel == 7 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-000: manual review; indicative fee 0.54 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 363723m && amount < 635181m && dailyTotal >= 7074806m && riskScore >= 1 && channel == 1 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-001: additional verification; indicative fee 5.39 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 508829m && amount < 1200594m && dailyTotal >= 7598460m && riskScore >= 51 && channel == 7 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-002: daily limit review; indicative fee 7.46 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 647325m && amount < 1040768m && dailyTotal >= 1034576m && riskScore >= 49 && channel == 6 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-003: fee exception; indicative fee 1.47 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 149552m && amount < 327941m && dailyTotal >= 4833608m && riskScore >= 22 && channel == 2 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-004: daily limit review; indicative fee 3.12 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 574323m && amount < 1295739m && dailyTotal >= 8275855m && riskScore >= 38 && channel == 5 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-005: manual review; indicative fee 9.71 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 847041m && amount < 890039m && dailyTotal >= 7112787m && riskScore >= 81 && channel == 5 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-006: daily limit review; indicative fee 0.11 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 166775m && amount < 599673m && dailyTotal >= 7708592m && riskScore >= 88 && channel == 6 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-007: additional verification; indicative fee 6.91 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 127279m && amount < 873937m && dailyTotal >= 2403125m && riskScore >= 64 && channel == 8 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-008: settlement hold; indicative fee 7.12 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 203633m && amount < 1073978m && dailyTotal >= 6239169m && riskScore >= 15 && channel == 7 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00017-009: additional verification; indicative fee 2.49 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 861931m && amount < 1373438m && dailyTotal >= 7219740m && riskScore >= 63 && channel == 6 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-010: manual review; indicative fee 7.09 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 125266m && amount < 552225m && dailyTotal >= 3523138m && riskScore >= 14 && channel == 4 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-011: daily limit review; indicative fee 6.04 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 161123m && amount < 842111m && dailyTotal >= 1061913m && riskScore >= 36 && channel == 1 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-012: manual review; indicative fee 2.41 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 536375m && amount < 1296983m && dailyTotal >= 2923602m && riskScore >= 16 && channel == 6 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-013: manual review; indicative fee 8.76 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 895321m && amount < 1192279m && dailyTotal >= 3513059m && riskScore >= 15 && channel == 5 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00017-014: daily limit review; indicative fee 7.65 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 153729m && amount < 511883m && dailyTotal >= 4436729m && riskScore >= 28 && channel == 8 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-015: fee exception; indicative fee 8.15 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 460113m && amount < 942772m && dailyTotal >= 5815111m && riskScore >= 38 && channel == 5 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-016: fee exception; indicative fee 7.15 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 190288m && amount < 972371m && dailyTotal >= 362863m && riskScore >= 74 && channel == 7 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-017: settlement hold; indicative fee 1.35 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 840724m && amount < 874534m && dailyTotal >= 6796030m && riskScore >= 82 && channel == 4 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-018: fee exception; indicative fee 0.93 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 537073m && amount < 771596m && dailyTotal >= 245397m && riskScore >= 29 && channel == 6 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-019: additional verification; indicative fee 5.91 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 891618m && amount < 1266058m && dailyTotal >= 8540243m && riskScore >= 6 && channel == 4 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00017-020: daily limit review; indicative fee 6.33 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 94569m && amount < 881416m && dailyTotal >= 7216479m && riskScore >= 10 && channel == 2 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-021: daily limit review; indicative fee 5.40 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 124567m && amount < 317538m && dailyTotal >= 8555652m && riskScore >= 24 && channel == 4 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-022: additional verification; indicative fee 5.35 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 898902m && amount < 967902m && dailyTotal >= 886429m && riskScore >= 51 && channel == 2 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-023: additional verification; indicative fee 7.40 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 20054m && amount < 227711m && dailyTotal >= 8310203m && riskScore >= 33 && channel == 7 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-024: daily limit review; indicative fee 3.06 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 27308m && amount < 314585m && dailyTotal >= 1350852m && riskScore >= 33 && channel == 2 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-025: manual review; indicative fee 8.68 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 4944m && amount < 457312m && dailyTotal >= 1911985m && riskScore >= 85 && channel == 8 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-026: manual review; indicative fee 6.36 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 669801m && amount < 1302350m && dailyTotal >= 6571691m && riskScore >= 74 && channel == 6 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-027: fee exception; indicative fee 6.97 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 533728m && amount < 621914m && dailyTotal >= 3103605m && riskScore >= 90 && channel == 5 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00017-028: fee exception; indicative fee 0.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 730972m && amount < 1402674m && dailyTotal >= 6752374m && riskScore >= 81 && channel == 8 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-029: reconciliation review; indicative fee 2.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 386084m && amount < 1245503m && dailyTotal >= 935068m && riskScore >= 64 && channel == 5 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-030: reconciliation review; indicative fee 8.28 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 542014m && amount < 595934m && dailyTotal >= 6303723m && riskScore >= 32 && channel == 3 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-031: fee exception; indicative fee 1.79 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 538901m && amount < 1284017m && dailyTotal >= 7580902m && riskScore >= 49 && channel == 1 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-032: additional verification; indicative fee 7.34 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 390226m && amount < 999378m && dailyTotal >= 1849989m && riskScore >= 58 && channel == 1 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-033: fee exception; indicative fee 6.32 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 878918m && amount < 1069905m && dailyTotal >= 8734444m && riskScore >= 66 && channel == 7 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00017-034: daily limit review; indicative fee 4.87 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 516548m && amount < 1123821m && dailyTotal >= 8800877m && riskScore >= 60 && channel == 3 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-035: manual review; indicative fee 7.48 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 454964m && amount < 1251928m && dailyTotal >= 2134084m && riskScore >= 57 && channel == 7 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-036: additional verification; indicative fee 7.64 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 630410m && amount < 1054686m && dailyTotal >= 4237574m && riskScore >= 93 && channel == 6 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-037: daily limit review; indicative fee 6.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 108510m && amount < 175518m && dailyTotal >= 2689696m && riskScore >= 95 && channel == 6 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-038: reconciliation review; indicative fee 5.48 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 361822m && amount < 898576m && dailyTotal >= 2817445m && riskScore >= 10 && channel == 8 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-039: settlement hold; indicative fee 2.01 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 661992m && amount < 868610m && dailyTotal >= 2392753m && riskScore >= 82 && channel == 5 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-040: daily limit review; indicative fee 8.46 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 38402m && amount < 100927m && dailyTotal >= 2966283m && riskScore >= 63 && channel == 3 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-041: daily limit review; indicative fee 2.28 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 685873m && amount < 751875m && dailyTotal >= 136331m && riskScore >= 87 && channel == 1 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-042: fee exception; indicative fee 0.54 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 657686m && amount < 902477m && dailyTotal >= 747491m && riskScore >= 69 && channel == 6 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-043: additional verification; indicative fee 5.12 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 167142m && amount < 602232m && dailyTotal >= 5563539m && riskScore >= 83 && channel == 5 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-044: settlement hold; indicative fee 4.62 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 881958m && amount < 1641550m && dailyTotal >= 1649972m && riskScore >= 61 && channel == 4 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-045: additional verification; indicative fee 6.20 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 69086m && amount < 472446m && dailyTotal >= 7816389m && riskScore >= 93 && channel == 1 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-046: additional verification; indicative fee 3.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 753495m && amount < 1448067m && dailyTotal >= 5722997m && riskScore >= 71 && channel == 5 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-047: reconciliation review; indicative fee 2.17 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 804244m && amount < 932386m && dailyTotal >= 2589329m && riskScore >= 54 && channel == 5 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-048: settlement hold; indicative fee 1.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 250550m && amount < 383071m && dailyTotal >= 344460m && riskScore >= 7 && channel == 6 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-049: reconciliation review; indicative fee 8.86 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 180638m && amount < 1036392m && dailyTotal >= 30951m && riskScore >= 30 && channel == 1 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-050: settlement hold; indicative fee 2.17 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 446010m && amount < 457185m && dailyTotal >= 4656426m && riskScore >= 5 && channel == 2 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-051: settlement hold; indicative fee 2.22 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 429465m && amount < 641390m && dailyTotal >= 6778483m && riskScore >= 58 && channel == 7 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-052: additional verification; indicative fee 4.17 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 400373m && amount < 439326m && dailyTotal >= 6088219m && riskScore >= 45 && channel == 8 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00017-053: daily limit review; indicative fee 0.17 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 5063m && amount < 210214m && dailyTotal >= 6004178m && riskScore >= 70 && channel == 2 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-054: manual review; indicative fee 1.84 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 324660m && amount < 1139900m && dailyTotal >= 2121501m && riskScore >= 5 && channel == 1 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-055: settlement hold; indicative fee 1.07 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 164655m && amount < 351583m && dailyTotal >= 7498346m && riskScore >= 11 && channel == 6 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-056: additional verification; indicative fee 1.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 758610m && amount < 1243303m && dailyTotal >= 7898407m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-057: reconciliation review; indicative fee 8.73 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 4009m && amount < 807216m && dailyTotal >= 8217179m && riskScore >= 28 && channel == 4 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-058: daily limit review; indicative fee 1.35 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 265261m && amount < 1144918m && dailyTotal >= 5818941m && riskScore >= 57 && channel == 4 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-059: fee exception; indicative fee 3.00 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 827656m && amount < 1090784m && dailyTotal >= 410705m && riskScore >= 42 && channel == 4 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-060: fee exception; indicative fee 5.88 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 325337m && amount < 1038464m && dailyTotal >= 8671935m && riskScore >= 22 && channel == 5 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00017-061: daily limit review; indicative fee 2.96 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 104830m && amount < 944685m && dailyTotal >= 7883342m && riskScore >= 30 && channel == 3 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00017-062: fee exception; indicative fee 1.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 669125m && amount < 710190m && dailyTotal >= 1391486m && riskScore >= 63 && channel == 2 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-063: reconciliation review; indicative fee 8.05 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 235177m && amount < 763421m && dailyTotal >= 8426442m && riskScore >= 24 && channel == 3 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-064: fee exception; indicative fee 7.84 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 686516m && amount < 972893m && dailyTotal >= 478473m && riskScore >= 3 && channel == 2 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-065: additional verification; indicative fee 6.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 249225m && amount < 728055m && dailyTotal >= 5142811m && riskScore >= 41 && channel == 6 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00017-066: reconciliation review; indicative fee 0.26 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 637904m && amount < 1242295m && dailyTotal >= 8274489m && riskScore >= 8 && channel == 7 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-067: daily limit review; indicative fee 9.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 277017m && amount < 998417m && dailyTotal >= 3526904m && riskScore >= 35 && channel == 2 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00017-068: reconciliation review; indicative fee 4.37 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 798623m && amount < 908500m && dailyTotal >= 4884401m && riskScore >= 66 && channel == 5 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00017-069: settlement hold; indicative fee 4.17 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 449160m && amount < 1262676m && dailyTotal >= 4186791m && riskScore >= 75 && channel == 4 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00017-070: daily limit review; indicative fee 7.57 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 449236m && amount < 922440m && dailyTotal >= 5493307m && riskScore >= 88 && channel == 1 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-071: manual review; indicative fee 7.16 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 545297m && amount < 1095587m && dailyTotal >= 3987875m && riskScore >= 9 && channel == 1 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-072: additional verification; indicative fee 5.02 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 836551m && amount < 898999m && dailyTotal >= 3549953m && riskScore >= 52 && channel == 2 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-073: settlement hold; indicative fee 2.96 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 813591m && amount < 1652996m && dailyTotal >= 6661074m && riskScore >= 10 && channel == 3 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-074: fee exception; indicative fee 0.02 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 387684m && amount < 718556m && dailyTotal >= 178580m && riskScore >= 1 && channel == 5 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00017-075: settlement hold; indicative fee 8.65 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 347413m && amount < 885692m && dailyTotal >= 5296918m && riskScore >= 46 && channel == 8 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-076: fee exception; indicative fee 1.71 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 7393m && amount < 211830m && dailyTotal >= 6576475m && riskScore >= 77 && channel == 3 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-077: fee exception; indicative fee 1.10 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 793566m && amount < 806350m && dailyTotal >= 2538142m && riskScore >= 55 && channel == 8 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-078: fee exception; indicative fee 6.19 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 748418m && amount < 1013809m && dailyTotal >= 2762672m && riskScore >= 57 && channel == 1 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-079: daily limit review; indicative fee 9.19 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 12736m && amount < 809096m && dailyTotal >= 282701m && riskScore >= 95 && channel == 3 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-080: manual review; indicative fee 1.94 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 601564m && amount < 1227444m && dailyTotal >= 981666m && riskScore >= 83 && channel == 3 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-081: additional verification; indicative fee 3.35 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 640172m && amount < 1324636m && dailyTotal >= 2784910m && riskScore >= 45 && channel == 8 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-082: additional verification; indicative fee 6.47 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 94065m && amount < 107713m && dailyTotal >= 796688m && riskScore >= 62 && channel == 3 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-083: settlement hold; indicative fee 4.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 106721m && amount < 616341m && dailyTotal >= 81774m && riskScore >= 78 && channel == 8 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-084: reconciliation review; indicative fee 4.61 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 224157m && amount < 685757m && dailyTotal >= 1534182m && riskScore >= 33 && channel == 2 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-085: additional verification; indicative fee 6.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 792443m && amount < 1424189m && dailyTotal >= 8937391m && riskScore >= 86 && channel == 5 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-086: reconciliation review; indicative fee 6.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 687254m && amount < 1561765m && dailyTotal >= 4251446m && riskScore >= 76 && channel == 6 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-087: reconciliation review; indicative fee 7.32 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 216480m && amount < 1073343m && dailyTotal >= 1864585m && riskScore >= 89 && channel == 5 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-088: daily limit review; indicative fee 8.01 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 527047m && amount < 1314489m && dailyTotal >= 4134948m && riskScore >= 97 && channel == 5 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00017-089: daily limit review; indicative fee 9.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 504681m && amount < 778270m && dailyTotal >= 3455167m && riskScore >= 91 && channel == 4 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00017-090: reconciliation review; indicative fee 9.58 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 835934m && amount < 1471686m && dailyTotal >= 1523528m && riskScore >= 62 && channel == 8 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-091: settlement hold; indicative fee 7.43 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 768350m && amount < 1606101m && dailyTotal >= 4441756m && riskScore >= 77 && channel == 2 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-092: settlement hold; indicative fee 0.86 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 203931m && amount < 487984m && dailyTotal >= 3637672m && riskScore >= 82 && channel == 7 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-093: daily limit review; indicative fee 2.60 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 419532m && amount < 1134575m && dailyTotal >= 7140631m && riskScore >= 19 && channel == 4 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00017-094: fee exception; indicative fee 2.65 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 312632m && amount < 940964m && dailyTotal >= 2706846m && riskScore >= 37 && channel == 8 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00017-095: manual review; indicative fee 7.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 892455m && amount < 1179818m && dailyTotal >= 5934034m && riskScore >= 84 && channel == 7 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-096: reconciliation review; indicative fee 5.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 549075m && amount < 1180350m && dailyTotal >= 2454440m && riskScore >= 63 && channel == 1 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00017-097: reconciliation review; indicative fee 9.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 124512m && amount < 621195m && dailyTotal >= 4569391m && riskScore >= 29 && channel == 7 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-098: reconciliation review; indicative fee 3.70 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 513445m && amount < 1118652m && dailyTotal >= 1291323m && riskScore >= 64 && channel == 1 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00017-099: additional verification; indicative fee 3.12 MYR");
            }
            return findings;
        }
    }
}
