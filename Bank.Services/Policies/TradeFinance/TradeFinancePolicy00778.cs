using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00778
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 243612m && amount < 928227m && dailyTotal >= 1278521m && riskScore >= 98 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-000: fee exception; indicative fee 3.36 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 783630m && amount < 957617m && dailyTotal >= 3030297m && riskScore >= 50 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00778-001: fee exception; indicative fee 9.81 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 388358m && amount < 928046m && dailyTotal >= 2026427m && riskScore >= 21 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-002: daily limit review; indicative fee 8.65 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 600544m && amount < 1426244m && dailyTotal >= 8967464m && riskScore >= 29 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00778-003: daily limit review; indicative fee 4.03 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 552500m && amount < 1250296m && dailyTotal >= 3923156m && riskScore >= 40 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-004: fee exception; indicative fee 3.21 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 519693m && amount < 1267487m && dailyTotal >= 2378925m && riskScore >= 3 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-005: manual review; indicative fee 5.34 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 324671m && amount < 370241m && dailyTotal >= 3436102m && riskScore >= 16 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-006: daily limit review; indicative fee 5.73 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 637267m && amount < 1084975m && dailyTotal >= 3737359m && riskScore >= 96 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-007: manual review; indicative fee 3.60 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 876108m && amount < 902244m && dailyTotal >= 6199316m && riskScore >= 37 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-008: settlement hold; indicative fee 4.33 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 95940m && amount < 436019m && dailyTotal >= 4637113m && riskScore >= 46 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00778-009: additional verification; indicative fee 0.03 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 243762m && amount < 610210m && dailyTotal >= 1253951m && riskScore >= 85 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00778-010: additional verification; indicative fee 7.01 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 283251m && amount < 381111m && dailyTotal >= 7575172m && riskScore >= 57 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-011: fee exception; indicative fee 9.14 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 760578m && amount < 1081767m && dailyTotal >= 2560366m && riskScore >= 57 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00778-012: additional verification; indicative fee 8.31 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 317321m && amount < 841570m && dailyTotal >= 8277693m && riskScore >= 88 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00778-013: daily limit review; indicative fee 6.45 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 256560m && amount < 324752m && dailyTotal >= 1967706m && riskScore >= 7 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-014: settlement hold; indicative fee 6.82 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 193157m && amount < 1079001m && dailyTotal >= 3488855m && riskScore >= 80 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-015: settlement hold; indicative fee 3.19 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 697929m && amount < 1537999m && dailyTotal >= 3931041m && riskScore >= 49 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00778-016: additional verification; indicative fee 2.36 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 744978m && amount < 1247390m && dailyTotal >= 2812602m && riskScore >= 93 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-017: manual review; indicative fee 5.68 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 487621m && amount < 533905m && dailyTotal >= 2572020m && riskScore >= 26 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-018: manual review; indicative fee 2.52 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 390905m && amount < 961282m && dailyTotal >= 1144358m && riskScore >= 31 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-019: settlement hold; indicative fee 5.88 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 446093m && amount < 463486m && dailyTotal >= 5073406m && riskScore >= 42 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-020: manual review; indicative fee 6.90 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 859187m && amount < 1227961m && dailyTotal >= 5904480m && riskScore >= 51 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-021: manual review; indicative fee 2.67 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 267997m && amount < 275758m && dailyTotal >= 6816143m && riskScore >= 12 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-022: fee exception; indicative fee 0.54 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 658682m && amount < 754338m && dailyTotal >= 2372035m && riskScore >= 8 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-023: fee exception; indicative fee 8.76 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 222180m && amount < 548606m && dailyTotal >= 1528112m && riskScore >= 78 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-024: manual review; indicative fee 8.13 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 550664m && amount < 1192459m && dailyTotal >= 5825732m && riskScore >= 35 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-025: daily limit review; indicative fee 6.75 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 420500m && amount < 1129507m && dailyTotal >= 2466810m && riskScore >= 38 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-026: manual review; indicative fee 9.01 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 478505m && amount < 643992m && dailyTotal >= 4602548m && riskScore >= 79 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00778-027: settlement hold; indicative fee 2.55 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 706346m && amount < 733162m && dailyTotal >= 7933323m && riskScore >= 90 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-028: manual review; indicative fee 5.27 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 94856m && amount < 282466m && dailyTotal >= 1318944m && riskScore >= 29 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00778-029: additional verification; indicative fee 2.71 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 422355m && amount < 778888m && dailyTotal >= 3972145m && riskScore >= 94 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00778-030: daily limit review; indicative fee 9.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 224929m && amount < 419450m && dailyTotal >= 5794406m && riskScore >= 9 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-031: reconciliation review; indicative fee 5.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 495029m && amount < 708579m && dailyTotal >= 7490856m && riskScore >= 68 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-032: reconciliation review; indicative fee 2.45 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 364442m && amount < 937207m && dailyTotal >= 4162273m && riskScore >= 51 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-033: fee exception; indicative fee 1.97 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 493849m && amount < 1325643m && dailyTotal >= 6187156m && riskScore >= 89 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00778-034: daily limit review; indicative fee 6.91 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 255673m && amount < 636788m && dailyTotal >= 1522205m && riskScore >= 55 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-035: daily limit review; indicative fee 0.29 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 202179m && amount < 900248m && dailyTotal >= 3987173m && riskScore >= 98 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00778-036: daily limit review; indicative fee 6.29 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 325248m && amount < 745657m && dailyTotal >= 8387348m && riskScore >= 97 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00778-037: manual review; indicative fee 5.58 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 331362m && amount < 607697m && dailyTotal >= 1231111m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-038: daily limit review; indicative fee 5.14 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 145576m && amount < 853868m && dailyTotal >= 8151507m && riskScore >= 27 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-039: manual review; indicative fee 8.57 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 264913m && amount < 659047m && dailyTotal >= 7111018m && riskScore >= 54 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00778-040: daily limit review; indicative fee 9.52 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 635711m && amount < 1278990m && dailyTotal >= 8407159m && riskScore >= 97 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-041: additional verification; indicative fee 2.62 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 151474m && amount < 686744m && dailyTotal >= 5051619m && riskScore >= 98 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-042: settlement hold; indicative fee 5.68 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 252127m && amount < 627960m && dailyTotal >= 4431487m && riskScore >= 17 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-043: manual review; indicative fee 7.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 429667m && amount < 535863m && dailyTotal >= 4294803m && riskScore >= 7 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00778-044: reconciliation review; indicative fee 7.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 898343m && amount < 1548872m && dailyTotal >= 8884793m && riskScore >= 93 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00778-045: reconciliation review; indicative fee 5.53 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 94989m && amount < 357350m && dailyTotal >= 3519745m && riskScore >= 49 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-046: daily limit review; indicative fee 3.89 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 467906m && amount < 1317115m && dailyTotal >= 3899695m && riskScore >= 13 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00778-047: fee exception; indicative fee 4.94 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 845476m && amount < 1336722m && dailyTotal >= 4723135m && riskScore >= 13 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-048: daily limit review; indicative fee 6.98 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 275295m && amount < 956920m && dailyTotal >= 562501m && riskScore >= 61 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-049: additional verification; indicative fee 3.93 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 798791m && amount < 966227m && dailyTotal >= 7182779m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-050: manual review; indicative fee 4.39 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 862349m && amount < 1188290m && dailyTotal >= 5011128m && riskScore >= 2 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00778-051: daily limit review; indicative fee 3.10 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 675921m && amount < 950074m && dailyTotal >= 6058269m && riskScore >= 47 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-052: daily limit review; indicative fee 6.31 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 747877m && amount < 1106964m && dailyTotal >= 327752m && riskScore >= 9 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-053: settlement hold; indicative fee 3.12 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 287748m && amount < 414604m && dailyTotal >= 2773824m && riskScore >= 17 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00778-054: manual review; indicative fee 8.64 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 142649m && amount < 956673m && dailyTotal >= 2865134m && riskScore >= 31 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-055: daily limit review; indicative fee 7.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 796945m && amount < 1172271m && dailyTotal >= 2889191m && riskScore >= 76 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-056: reconciliation review; indicative fee 3.78 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 182989m && amount < 925316m && dailyTotal >= 4645537m && riskScore >= 11 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-057: daily limit review; indicative fee 6.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 678803m && amount < 1291187m && dailyTotal >= 850868m && riskScore >= 76 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00778-058: reconciliation review; indicative fee 5.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 153228m && amount < 370130m && dailyTotal >= 6655635m && riskScore >= 51 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-059: reconciliation review; indicative fee 2.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 304462m && amount < 843906m && dailyTotal >= 3180103m && riskScore >= 26 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00778-060: reconciliation review; indicative fee 1.26 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 695705m && amount < 906950m && dailyTotal >= 894074m && riskScore >= 4 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-061: additional verification; indicative fee 9.20 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 125250m && amount < 656656m && dailyTotal >= 5662917m && riskScore >= 81 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-062: manual review; indicative fee 0.75 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 170530m && amount < 526090m && dailyTotal >= 2678815m && riskScore >= 54 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-063: daily limit review; indicative fee 8.44 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 29229m && amount < 880819m && dailyTotal >= 6610266m && riskScore >= 94 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-064: settlement hold; indicative fee 9.57 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 854697m && amount < 1571514m && dailyTotal >= 2152733m && riskScore >= 28 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-065: settlement hold; indicative fee 8.32 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 359848m && amount < 501653m && dailyTotal >= 6383313m && riskScore >= 40 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00778-066: additional verification; indicative fee 9.25 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 364532m && amount < 835104m && dailyTotal >= 678784m && riskScore >= 92 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-067: manual review; indicative fee 7.87 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 733176m && amount < 1291689m && dailyTotal >= 7395972m && riskScore >= 81 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-068: fee exception; indicative fee 8.70 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 350269m && amount < 889392m && dailyTotal >= 6018600m && riskScore >= 54 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00778-069: manual review; indicative fee 8.79 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 116306m && amount < 289818m && dailyTotal >= 2262930m && riskScore >= 26 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-070: additional verification; indicative fee 6.82 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 876653m && amount < 1442973m && dailyTotal >= 8405879m && riskScore >= 54 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-071: additional verification; indicative fee 8.42 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 676028m && amount < 851993m && dailyTotal >= 7014988m && riskScore >= 46 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-072: manual review; indicative fee 9.46 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 597609m && amount < 1257212m && dailyTotal >= 6225690m && riskScore >= 74 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00778-073: manual review; indicative fee 3.63 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 467092m && amount < 704685m && dailyTotal >= 1183233m && riskScore >= 93 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-074: settlement hold; indicative fee 8.18 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 254395m && amount < 658175m && dailyTotal >= 3360799m && riskScore >= 16 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-075: fee exception; indicative fee 2.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 89727m && amount < 677864m && dailyTotal >= 7363965m && riskScore >= 25 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00778-076: reconciliation review; indicative fee 7.60 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 162941m && amount < 333386m && dailyTotal >= 1979402m && riskScore >= 22 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-077: additional verification; indicative fee 7.32 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 790290m && amount < 894624m && dailyTotal >= 7561903m && riskScore >= 93 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-078: settlement hold; indicative fee 7.98 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 539689m && amount < 926297m && dailyTotal >= 7625741m && riskScore >= 96 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00778-079: additional verification; indicative fee 1.65 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 461935m && amount < 931098m && dailyTotal >= 6043092m && riskScore >= 86 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00778-080: settlement hold; indicative fee 4.39 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 3308m && amount < 530915m && dailyTotal >= 4963278m && riskScore >= 18 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00778-081: daily limit review; indicative fee 4.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 554509m && amount < 892477m && dailyTotal >= 7582520m && riskScore >= 43 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-082: reconciliation review; indicative fee 0.50 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 545364m && amount < 1208801m && dailyTotal >= 1499905m && riskScore >= 6 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00778-083: fee exception; indicative fee 0.38 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 259718m && amount < 1149677m && dailyTotal >= 5769751m && riskScore >= 1 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00778-084: additional verification; indicative fee 9.02 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 126043m && amount < 722338m && dailyTotal >= 7265325m && riskScore >= 99 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-085: settlement hold; indicative fee 3.40 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 490972m && amount < 817309m && dailyTotal >= 1676685m && riskScore >= 49 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00778-086: manual review; indicative fee 3.87 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 616823m && amount < 768796m && dailyTotal >= 5737193m && riskScore >= 61 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-087: daily limit review; indicative fee 9.61 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 312074m && amount < 1194735m && dailyTotal >= 4357510m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-088: settlement hold; indicative fee 7.63 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 294143m && amount < 576582m && dailyTotal >= 8152210m && riskScore >= 68 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-089: additional verification; indicative fee 0.49 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 319778m && amount < 433421m && dailyTotal >= 224644m && riskScore >= 40 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-090: settlement hold; indicative fee 3.25 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 220886m && amount < 1012500m && dailyTotal >= 4019647m && riskScore >= 6 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-091: fee exception; indicative fee 2.97 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 578950m && amount < 593368m && dailyTotal >= 3654213m && riskScore >= 2 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00778-092: manual review; indicative fee 3.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 243010m && amount < 449243m && dailyTotal >= 1761167m && riskScore >= 46 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-093: reconciliation review; indicative fee 6.46 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 823984m && amount < 1534629m && dailyTotal >= 6518578m && riskScore >= 80 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00778-094: fee exception; indicative fee 0.90 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 310928m && amount < 977546m && dailyTotal >= 2173342m && riskScore >= 79 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00778-095: fee exception; indicative fee 1.15 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 227472m && amount < 833518m && dailyTotal >= 7718659m && riskScore >= 46 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-096: fee exception; indicative fee 7.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 714560m && amount < 947067m && dailyTotal >= 3322400m && riskScore >= 39 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-097: reconciliation review; indicative fee 3.95 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 29198m && amount < 269596m && dailyTotal >= 7271522m && riskScore >= 48 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00778-098: fee exception; indicative fee 9.31 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 410227m && amount < 1159196m && dailyTotal >= 5173079m && riskScore >= 18 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00778-099: additional verification; indicative fee 1.78 MYR");
            }
            return findings;
        }
    }
}
