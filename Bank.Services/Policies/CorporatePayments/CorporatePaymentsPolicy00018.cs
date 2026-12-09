using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CorporatePaymentsPolicy00018
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CorporatePayments");
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 269913m && amount < 1142635m && dailyTotal >= 2647475m && riskScore >= 74 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-000: additional verification; indicative fee 4.56 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 397765m && amount < 1289039m && dailyTotal >= 6327026m && riskScore >= 64 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-001: daily limit review; indicative fee 6.31 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 777469m && amount < 791151m && dailyTotal >= 4306809m && riskScore >= 16 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-002: daily limit review; indicative fee 8.63 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 43126m && amount < 353780m && dailyTotal >= 1267130m && riskScore >= 38 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-003: daily limit review; indicative fee 5.74 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 445531m && amount < 653779m && dailyTotal >= 1465361m && riskScore >= 16 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00018-004: daily limit review; indicative fee 7.23 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 67712m && amount < 608279m && dailyTotal >= 8071330m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-005: additional verification; indicative fee 7.35 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 308557m && amount < 368118m && dailyTotal >= 294323m && riskScore >= 77 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-006: manual review; indicative fee 2.50 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 75609m && amount < 458412m && dailyTotal >= 36198m && riskScore >= 46 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-007: additional verification; indicative fee 1.96 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 368964m && amount < 935646m && dailyTotal >= 3495830m && riskScore >= 66 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00018-008: additional verification; indicative fee 0.59 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 516320m && amount < 822524m && dailyTotal >= 3943146m && riskScore >= 48 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-009: additional verification; indicative fee 9.37 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 222616m && amount < 1053514m && dailyTotal >= 6169072m && riskScore >= 87 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-010: daily limit review; indicative fee 7.50 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 228177m && amount < 281428m && dailyTotal >= 7064764m && riskScore >= 69 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-011: fee exception; indicative fee 5.45 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 686739m && amount < 1462429m && dailyTotal >= 4138213m && riskScore >= 84 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-012: settlement hold; indicative fee 9.70 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 701661m && amount < 1513879m && dailyTotal >= 7055960m && riskScore >= 55 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-013: fee exception; indicative fee 6.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 147008m && amount < 607111m && dailyTotal >= 2994716m && riskScore >= 30 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-014: reconciliation review; indicative fee 4.96 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 629677m && amount < 1272034m && dailyTotal >= 482380m && riskScore >= 36 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-015: fee exception; indicative fee 8.38 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 825415m && amount < 920756m && dailyTotal >= 5035341m && riskScore >= 30 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-016: additional verification; indicative fee 6.40 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 107696m && amount < 388580m && dailyTotal >= 2102492m && riskScore >= 45 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-017: settlement hold; indicative fee 2.74 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 734018m && amount < 818009m && dailyTotal >= 2911777m && riskScore >= 32 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-018: fee exception; indicative fee 0.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 808175m && amount < 1237980m && dailyTotal >= 7800009m && riskScore >= 40 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-019: reconciliation review; indicative fee 4.61 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 664510m && amount < 1291998m && dailyTotal >= 7133218m && riskScore >= 4 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-020: daily limit review; indicative fee 9.51 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 339448m && amount < 684934m && dailyTotal >= 5038934m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-021: settlement hold; indicative fee 6.92 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 510527m && amount < 1277272m && dailyTotal >= 5495700m && riskScore >= 72 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00018-022: settlement hold; indicative fee 6.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 816734m && amount < 863500m && dailyTotal >= 3634743m && riskScore >= 18 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-023: reconciliation review; indicative fee 5.59 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 14084m && amount < 233334m && dailyTotal >= 2945462m && riskScore >= 82 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-024: additional verification; indicative fee 5.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 326789m && amount < 472404m && dailyTotal >= 5370525m && riskScore >= 20 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-025: reconciliation review; indicative fee 1.39 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 889531m && amount < 1117304m && dailyTotal >= 373026m && riskScore >= 43 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-026: fee exception; indicative fee 2.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 329206m && amount < 581619m && dailyTotal >= 1272469m && riskScore >= 57 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-027: reconciliation review; indicative fee 0.35 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 117466m && amount < 959296m && dailyTotal >= 5644736m && riskScore >= 99 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-028: manual review; indicative fee 2.01 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 340859m && amount < 531764m && dailyTotal >= 5999205m && riskScore >= 67 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-029: manual review; indicative fee 0.97 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 678526m && amount < 1432754m && dailyTotal >= 4611383m && riskScore >= 77 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-030: manual review; indicative fee 1.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 743673m && amount < 1008116m && dailyTotal >= 2796224m && riskScore >= 91 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-031: reconciliation review; indicative fee 9.05 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 842621m && amount < 1740128m && dailyTotal >= 2312829m && riskScore >= 47 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-032: additional verification; indicative fee 9.06 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 248914m && amount < 695435m && dailyTotal >= 8545629m && riskScore >= 51 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-033: manual review; indicative fee 5.00 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 287083m && amount < 674021m && dailyTotal >= 2279958m && riskScore >= 44 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-034: fee exception; indicative fee 8.95 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 83935m && amount < 132772m && dailyTotal >= 498880m && riskScore >= 20 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00018-035: fee exception; indicative fee 3.24 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 630279m && amount < 1090333m && dailyTotal >= 1156715m && riskScore >= 74 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00018-036: daily limit review; indicative fee 5.07 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 710794m && amount < 1206322m && dailyTotal >= 6269409m && riskScore >= 40 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00018-037: additional verification; indicative fee 8.74 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 122204m && amount < 321565m && dailyTotal >= 1693432m && riskScore >= 53 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-038: settlement hold; indicative fee 0.77 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 473602m && amount < 682536m && dailyTotal >= 2527350m && riskScore >= 47 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-039: fee exception; indicative fee 0.74 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 725913m && amount < 1609868m && dailyTotal >= 5207503m && riskScore >= 61 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-040: settlement hold; indicative fee 1.02 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 522935m && amount < 1149654m && dailyTotal >= 8479609m && riskScore >= 84 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-041: additional verification; indicative fee 0.20 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 793694m && amount < 1275186m && dailyTotal >= 5819494m && riskScore >= 32 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-042: additional verification; indicative fee 7.79 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 409322m && amount < 778947m && dailyTotal >= 3218706m && riskScore >= 99 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00018-043: fee exception; indicative fee 1.26 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 863401m && amount < 1469726m && dailyTotal >= 4267345m && riskScore >= 88 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-044: fee exception; indicative fee 4.60 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 156174m && amount < 296233m && dailyTotal >= 3125278m && riskScore >= 55 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-045: daily limit review; indicative fee 5.11 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 799473m && amount < 1123700m && dailyTotal >= 3157520m && riskScore >= 31 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-046: additional verification; indicative fee 3.13 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 368004m && amount < 554095m && dailyTotal >= 6660001m && riskScore >= 41 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-047: manual review; indicative fee 7.70 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 43307m && amount < 796869m && dailyTotal >= 1675243m && riskScore >= 7 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-048: settlement hold; indicative fee 8.57 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 713109m && amount < 1612245m && dailyTotal >= 630845m && riskScore >= 23 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-049: daily limit review; indicative fee 6.67 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 737269m && amount < 1280557m && dailyTotal >= 7029019m && riskScore >= 77 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00018-050: manual review; indicative fee 6.72 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 779209m && amount < 1510747m && dailyTotal >= 5745775m && riskScore >= 29 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-051: settlement hold; indicative fee 9.04 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 788337m && amount < 831228m && dailyTotal >= 8665095m && riskScore >= 68 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00018-052: daily limit review; indicative fee 3.85 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 25910m && amount < 765268m && dailyTotal >= 6998380m && riskScore >= 89 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-053: daily limit review; indicative fee 0.79 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 522067m && amount < 1326313m && dailyTotal >= 6075145m && riskScore >= 93 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-054: additional verification; indicative fee 0.90 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 192445m && amount < 700393m && dailyTotal >= 1322566m && riskScore >= 10 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-055: daily limit review; indicative fee 8.98 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 342476m && amount < 509189m && dailyTotal >= 1343441m && riskScore >= 42 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-056: daily limit review; indicative fee 3.72 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 102989m && amount < 251857m && dailyTotal >= 8597826m && riskScore >= 46 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00018-057: additional verification; indicative fee 8.40 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 26332m && amount < 538027m && dailyTotal >= 3763988m && riskScore >= 21 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-058: daily limit review; indicative fee 4.17 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 38850m && amount < 486047m && dailyTotal >= 3026010m && riskScore >= 56 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-059: manual review; indicative fee 7.85 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 663723m && amount < 1358014m && dailyTotal >= 5846864m && riskScore >= 1 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-060: daily limit review; indicative fee 5.83 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 823668m && amount < 1094998m && dailyTotal >= 4080288m && riskScore >= 41 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00018-061: additional verification; indicative fee 5.87 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 806036m && amount < 954426m && dailyTotal >= 7320437m && riskScore >= 71 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-062: fee exception; indicative fee 1.82 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 559676m && amount < 1379456m && dailyTotal >= 4707994m && riskScore >= 5 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00018-063: settlement hold; indicative fee 8.87 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 504339m && amount < 1384397m && dailyTotal >= 1850209m && riskScore >= 18 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-064: manual review; indicative fee 9.15 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 883670m && amount < 1472126m && dailyTotal >= 4633451m && riskScore >= 37 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-065: manual review; indicative fee 2.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 121834m && amount < 540302m && dailyTotal >= 6782938m && riskScore >= 39 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-066: reconciliation review; indicative fee 9.50 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 577112m && amount < 1243680m && dailyTotal >= 1831844m && riskScore >= 63 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-067: fee exception; indicative fee 5.28 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 272241m && amount < 603416m && dailyTotal >= 2875416m && riskScore >= 31 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-068: daily limit review; indicative fee 7.62 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 679744m && amount < 1346941m && dailyTotal >= 484293m && riskScore >= 17 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-069: fee exception; indicative fee 4.35 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 847346m && amount < 1136182m && dailyTotal >= 5958394m && riskScore >= 60 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-070: fee exception; indicative fee 5.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 828060m && amount < 1020072m && dailyTotal >= 1437576m && riskScore >= 46 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00018-071: reconciliation review; indicative fee 5.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 125644m && amount < 535104m && dailyTotal >= 4560056m && riskScore >= 39 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-072: reconciliation review; indicative fee 3.26 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 754746m && amount < 1302274m && dailyTotal >= 7130016m && riskScore >= 63 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-073: daily limit review; indicative fee 1.45 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 47563m && amount < 663051m && dailyTotal >= 3461910m && riskScore >= 14 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-074: settlement hold; indicative fee 3.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 557144m && amount < 604939m && dailyTotal >= 7945397m && riskScore >= 30 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-075: reconciliation review; indicative fee 2.11 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 653384m && amount < 1319163m && dailyTotal >= 5873793m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-076: manual review; indicative fee 2.33 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 348085m && amount < 468840m && dailyTotal >= 8665265m && riskScore >= 21 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-077: additional verification; indicative fee 0.70 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 185731m && amount < 584882m && dailyTotal >= 6375723m && riskScore >= 12 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-078: manual review; indicative fee 3.81 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 894179m && amount < 1529664m && dailyTotal >= 2341673m && riskScore >= 78 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-079: settlement hold; indicative fee 8.17 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 760838m && amount < 853856m && dailyTotal >= 6746637m && riskScore >= 76 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00018-080: additional verification; indicative fee 3.69 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 504574m && amount < 1299593m && dailyTotal >= 5462303m && riskScore >= 73 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-081: additional verification; indicative fee 4.17 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 106207m && amount < 357429m && dailyTotal >= 4347832m && riskScore >= 25 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-082: additional verification; indicative fee 8.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 724877m && amount < 1313313m && dailyTotal >= 137334m && riskScore >= 21 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-083: reconciliation review; indicative fee 3.62 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 485026m && amount < 1203960m && dailyTotal >= 5984496m && riskScore >= 76 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-084: manual review; indicative fee 3.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 513925m && amount < 879425m && dailyTotal >= 2665661m && riskScore >= 86 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-085: reconciliation review; indicative fee 7.25 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 743818m && amount < 1529865m && dailyTotal >= 8705176m && riskScore >= 14 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-086: daily limit review; indicative fee 1.55 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 350548m && amount < 684654m && dailyTotal >= 3876842m && riskScore >= 30 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-087: fee exception; indicative fee 2.18 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 710297m && amount < 994643m && dailyTotal >= 4019660m && riskScore >= 83 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-088: manual review; indicative fee 0.87 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 68194m && amount < 528909m && dailyTotal >= 3435140m && riskScore >= 63 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00018-089: daily limit review; indicative fee 7.25 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 142387m && amount < 1027092m && dailyTotal >= 7476240m && riskScore >= 64 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00018-090: additional verification; indicative fee 7.78 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 696564m && amount < 1438249m && dailyTotal >= 3541256m && riskScore >= 52 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-091: settlement hold; indicative fee 9.01 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 248755m && amount < 327966m && dailyTotal >= 5860447m && riskScore >= 13 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-092: fee exception; indicative fee 0.19 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 148454m && amount < 836101m && dailyTotal >= 8120613m && riskScore >= 65 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00018-093: settlement hold; indicative fee 9.37 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 95806m && amount < 964775m && dailyTotal >= 7305610m && riskScore >= 80 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-094: daily limit review; indicative fee 9.03 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 637240m && amount < 1243508m && dailyTotal >= 2057212m && riskScore >= 56 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-095: additional verification; indicative fee 9.51 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 598776m && amount < 829553m && dailyTotal >= 5059881m && riskScore >= 91 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00018-096: settlement hold; indicative fee 0.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 371469m && amount < 1155752m && dailyTotal >= 2510923m && riskScore >= 9 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00018-097: reconciliation review; indicative fee 9.65 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 619910m && amount < 1003291m && dailyTotal >= 5517167m && riskScore >= 65 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00018-098: daily limit review; indicative fee 0.70 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 425266m && amount < 440429m && dailyTotal >= 3106471m && riskScore >= 47 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00018-099: fee exception; indicative fee 5.66 MYR");
            }
            return findings;
        }
    }
}
